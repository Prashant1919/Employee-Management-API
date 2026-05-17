using AutoMapper;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Payroll;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Services;

public class PayrollService : IPayrollService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PayrollService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PayrollResponseDto> GenerateAsync(GeneratePayrollDto dto)
    {
        var employee = await _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId && e.IsActive)
            ?? throw new KeyNotFoundException("Employee not found.");

        if (await _uow.PayrollRecords.AnyAsync(p => p.EmployeeId == dto.EmployeeId && p.Month == dto.Month && p.Year == dto.Year))
            throw new InvalidOperationException($"Payroll already generated for {dto.Month}/{dto.Year}.");

        // ── Calculate salary components ─────────────────────────────────
        var basicSalary = dto.OverrideBasicSalary ?? employee.BasicSalary;
        var hra = Math.Round(basicSalary * 0.40m, 2);               // 40% HRA
        var transport = 1600m;                                         // Fixed transport
        var grossSalary = basicSalary + hra + transport + dto.OtherAllowances;

        var pf = Math.Round(basicSalary * 0.12m, 2);                 // 12% PF
        var tax = CalculateTax(grossSalary * 12) / 12;               // Monthly TDS
        var totalDeductions = pf + tax + dto.OtherDeductions;
        var netSalary = grossSalary - totalDeductions;

        // ── Attendance summary ──────────────────────────────────────────
        var workingDays = GetWorkingDaysInMonth(dto.Year, dto.Month);
        var attendances = await _uow.Attendances.FindAsync(
            a => a.EmployeeId == dto.EmployeeId &&
                 a.Date.Year == dto.Year &&
                 a.Date.Month == dto.Month);

        var presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
        var halfDays = attendances.Count(a => a.Status == AttendanceStatus.HalfDay);
        var leaveDays = attendances.Count(a => a.Status == AttendanceStatus.OnLeave);
        var effectivePresentDays = presentDays + (halfDays / 2);

        var payroll = new PayrollRecord
        {
            EmployeeId = dto.EmployeeId,
            Month = dto.Month,
            Year = dto.Year,
            BasicSalary = basicSalary,
            HRA = hra,
            TransportAllowance = transport,
            OtherAllowances = dto.OtherAllowances,
            GrossSalary = grossSalary,
            PFDeduction = pf,
            TaxDeduction = Math.Round(tax, 2),
            OtherDeductions = dto.OtherDeductions,
            TotalDeductions = Math.Round(totalDeductions, 2),
            NetSalary = Math.Round(netSalary, 2),
            WorkingDays = workingDays,
            PresentDays = effectivePresentDays,
            LeaveDays = leaveDays,
            IsPaid = false,
            Remarks = dto.Remarks
        };

        await _uow.PayrollRecords.AddAsync(payroll);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(payroll.Id);
    }

    public async Task<PagedResponse<PayrollResponseDto>> GetAllAsync(PayrollFilterDto filter)
    {
        var query = _uow.PayrollRecords.Query()
            .Include(p => p.Employee).ThenInclude(e => e.Department)
            .Include(p => p.Employee).ThenInclude(e => e.Designation)
            .AsQueryable();

        if (filter.EmployeeId.HasValue) query = query.Where(p => p.EmployeeId == filter.EmployeeId);
        if (filter.Month.HasValue) query = query.Where(p => p.Month == filter.Month);
        if (filter.Year.HasValue) query = query.Where(p => p.Year == filter.Year);
        if (filter.IsPaid.HasValue) query = query.Where(p => p.IsPaid == filter.IsPaid);

        var total = await query.CountAsync();
        var list = await query
            .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<PayrollResponseDto>
        {
            Data = _mapper.Map<IEnumerable<PayrollResponseDto>>(list),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<PayrollResponseDto> GetByIdAsync(int id)
    {
        var payroll = await _uow.PayrollRecords.Query()
            .Include(p => p.Employee).ThenInclude(e => e.Department)
            .Include(p => p.Employee).ThenInclude(e => e.Designation)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException($"Payroll record {id} not found.");
        return _mapper.Map<PayrollResponseDto>(payroll);
    }

    public async Task<PayrollResponseDto> MarkAsPaidAsync(int payrollId)
    {
        var payroll = await _uow.PayrollRecords.GetByIdAsync(payrollId)
            ?? throw new KeyNotFoundException("Payroll record not found.");

        if (payroll.IsPaid)
            throw new InvalidOperationException("Payroll is already marked as paid.");

        payroll.IsPaid = true;
        payroll.PaidOn = DateTime.UtcNow;
        _uow.PayrollRecords.Update(payroll);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(payrollId);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private static int GetWorkingDaysInMonth(int year, int month)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        int workingDays = 0;
        for (int day = 1; day <= daysInMonth; day++)
        {
            var dt = new DateTime(year, month, day);
            if (dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday)
                workingDays++;
        }
        return workingDays;
    }

    private static decimal CalculateTax(decimal annualSalary)
    {
        // Simplified Indian income tax (New regime FY 2024-25)
        if (annualSalary <= 300000) return 0;
        if (annualSalary <= 600000) return (annualSalary - 300000) * 0.05m;
        if (annualSalary <= 900000) return 15000 + (annualSalary - 600000) * 0.10m;
        if (annualSalary <= 1200000) return 45000 + (annualSalary - 900000) * 0.15m;
        if (annualSalary <= 1500000) return 90000 + (annualSalary - 1200000) * 0.20m;
        return 150000 + (annualSalary - 1500000) * 0.30m;
    }
}
