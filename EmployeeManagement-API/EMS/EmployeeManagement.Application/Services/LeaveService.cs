using AutoMapper;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Leave;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Services;

public class LeaveService : ILeaveService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public LeaveService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<LeaveRequestResponseDto> ApplyAsync(ApplyLeaveDto dto)
    {
        if (!await _uow.Employees.AnyAsync(e => e.Id == dto.EmployeeId && e.IsActive))
            throw new KeyNotFoundException("Employee not found.");

        if (dto.FromDate > dto.ToDate)
            throw new InvalidOperationException("From date cannot be after To date.");

        int totalDays = (dto.ToDate.DayNumber - dto.FromDate.DayNumber) + 1;

        // Check leave balance (skip for Unpaid)
        if (dto.LeaveType != LeaveType.Unpaid)
        {
            var balance = await _uow.LeaveBalances.FirstOrDefaultAsync(
                b => b.EmployeeId == dto.EmployeeId &&
                     b.LeaveType == dto.LeaveType &&
                     b.Year == dto.FromDate.Year);

            if (balance == null || (balance.TotalAllotted - balance.Used) < totalDays)
                throw new InvalidOperationException("Insufficient leave balance.");
        }

        var leave = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveType = dto.LeaveType,
            FromDate = dto.FromDate,
            ToDate = dto.ToDate,
            TotalDays = totalDays,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending
        };

        await _uow.LeaveRequests.AddAsync(leave);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(leave.Id);
    }

    public async Task<LeaveRequestResponseDto> ApproveOrRejectAsync(int leaveId, int approverUserId, ApproveRejectLeaveDto dto)
    {
        var leave = await _uow.LeaveRequests.GetByIdAsync(leaveId)
            ?? throw new KeyNotFoundException("Leave request not found.");

        if (leave.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending requests can be approved or rejected.");

        leave.Status = dto.Status;
        leave.ApprovedById = approverUserId;
        leave.ApprovedAt = DateTime.UtcNow;
        leave.RejectionReason = dto.Status == LeaveStatus.Rejected ? dto.RejectionReason : null;

        if (dto.Status == LeaveStatus.Approved && leave.LeaveType != LeaveType.Unpaid)
        {
            var balance = await _uow.LeaveBalances.FirstOrDefaultAsync(
                b => b.EmployeeId == leave.EmployeeId &&
                     b.LeaveType == leave.LeaveType &&
                     b.Year == leave.FromDate.Year);

            if (balance != null)
            {
                balance.Used += leave.TotalDays;
                _uow.LeaveBalances.Update(balance);
            }
        }

        _uow.LeaveRequests.Update(leave);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(leaveId);
    }

    public async Task<LeaveRequestResponseDto> CancelAsync(int leaveId, int employeeId)
    {
        var leave = await _uow.LeaveRequests.GetByIdAsync(leaveId)
            ?? throw new KeyNotFoundException("Leave request not found.");

        if (leave.EmployeeId != employeeId)
            throw new UnauthorizedAccessException("You can only cancel your own leave requests.");

        if (leave.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending requests can be cancelled.");

        leave.Status = LeaveStatus.Cancelled;
        _uow.LeaveRequests.Update(leave);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(leaveId);
    }

    public async Task<PagedResponse<LeaveRequestResponseDto>> GetAllAsync(LeaveFilterDto filter)
    {
        var query = _uow.LeaveRequests.Query()
            .Include(l => l.Employee)
            .Include(l => l.ApprovedBy)
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
            query = query.Where(l => l.EmployeeId == filter.EmployeeId);

        if (filter.Status.HasValue)
            query = query.Where(l => l.Status == filter.Status);

        if (filter.LeaveType.HasValue)
            query = query.Where(l => l.LeaveType == filter.LeaveType);

        if (filter.Year.HasValue)
            query = query.Where(l => l.FromDate.Year == filter.Year);

        var total = await query.CountAsync();
        var list = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<LeaveRequestResponseDto>
        {
            Data = _mapper.Map<IEnumerable<LeaveRequestResponseDto>>(list),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<LeaveRequestResponseDto> GetByIdAsync(int id)
    {
        var leave = await _uow.LeaveRequests.Query()
            .Include(l => l.Employee)
            .Include(l => l.ApprovedBy)
            .FirstOrDefaultAsync(l => l.Id == id)
            ?? throw new KeyNotFoundException($"Leave request {id} not found.");
        return _mapper.Map<LeaveRequestResponseDto>(leave);
    }

    public async Task<LeaveBalanceResponseDto> GetBalanceAsync(int employeeId, int year)
    {
        var employee = await _uow.Employees.GetByIdAsync(employeeId)
            ?? throw new KeyNotFoundException("Employee not found.");

        var balances = await _uow.LeaveBalances.FindAsync(
            b => b.EmployeeId == employeeId && b.Year == year);

        return new LeaveBalanceResponseDto
        {
            EmployeeId = employeeId,
            EmployeeName = employee.FullName,
            Year = year,
            Balances = _mapper.Map<List<LeaveBalanceItemDto>>(balances)
        };
    }
}
