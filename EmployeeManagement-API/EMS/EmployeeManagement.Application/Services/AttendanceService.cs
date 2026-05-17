using AutoMapper;
using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AttendanceService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto)
    {
        if (!await _uow.Employees.AnyAsync(e => e.Id == dto.EmployeeId && e.IsActive))
            throw new KeyNotFoundException("Employee not found.");

        if (await _uow.Attendances.AnyAsync(a => a.EmployeeId == dto.EmployeeId && a.Date == dto.Date))
            throw new InvalidOperationException("Attendance already marked for this date.");

        var attendance = new Attendance
        {
            EmployeeId = dto.EmployeeId,
            Date = dto.Date,
            CheckIn = dto.CheckIn,
            Status = AttendanceStatus.Present
        };

        await _uow.Attendances.AddAsync(attendance);
        await _uow.SaveChangesAsync();
        return await GetAttendanceWithEmployeeAsync(attendance.Id);
    }

    public async Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto)
    {
        var attendance = await _uow.Attendances.FirstOrDefaultAsync(
            a => a.EmployeeId == dto.EmployeeId && a.Date == dto.Date)
            ?? throw new KeyNotFoundException("Check-in record not found for this date.");

        if (attendance.CheckOut.HasValue)
            throw new InvalidOperationException("Already checked out for today.");

        attendance.CheckOut = dto.CheckOut;

        if (attendance.CheckIn.HasValue)
        {
            var totalMinutes = (dto.CheckOut.ToTimeSpan() - attendance.CheckIn.Value.ToTimeSpan()).TotalMinutes;
            attendance.WorkingHours = Math.Round(totalMinutes / 60.0, 2);
            attendance.Status = attendance.WorkingHours < 4 ? AttendanceStatus.HalfDay : AttendanceStatus.Present;
        }

        _uow.Attendances.Update(attendance);
        await _uow.SaveChangesAsync();
        return await GetAttendanceWithEmployeeAsync(attendance.Id);
    }

    public async Task<PagedResponse<AttendanceResponseDto>> GetAllAsync(AttendanceFilterDto filter)
    {
        var query = _uow.Attendances.Query()
            .Include(a => a.Employee)
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
            query = query.Where(a => a.EmployeeId == filter.EmployeeId);

        if (filter.FromDate.HasValue)
            query = query.Where(a => a.Date >= filter.FromDate);

        if (filter.ToDate.HasValue)
            query = query.Where(a => a.Date <= filter.ToDate);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status);

        var total = await query.CountAsync();
        var list = await query
            .OrderByDescending(a => a.Date)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<AttendanceResponseDto>
        {
            Data = _mapper.Map<IEnumerable<AttendanceResponseDto>>(list),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<AttendanceResponseDto?> GetTodayAttendanceAsync(int employeeId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var attendance = await _uow.Attendances.Query()
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        return attendance == null ? null : _mapper.Map<AttendanceResponseDto>(attendance);
    }

    public async Task BulkMarkAttendanceAsync(BulkAttendanceDto dto)
    {
        foreach (var item in dto.Attendances)
        {
            var exists = await _uow.Attendances.FirstOrDefaultAsync(
                a => a.EmployeeId == item.EmployeeId && a.Date == dto.Date);

            if (exists != null)
            {
                exists.Status = item.Status;
                exists.Remarks = item.Remarks;
                _uow.Attendances.Update(exists);
            }
            else
            {
                await _uow.Attendances.AddAsync(new Attendance
                {
                    EmployeeId = item.EmployeeId,
                    Date = dto.Date,
                    Status = item.Status,
                    Remarks = item.Remarks
                });
            }
        }
        await _uow.SaveChangesAsync();
    }

    private async Task<AttendanceResponseDto> GetAttendanceWithEmployeeAsync(int id)
    {
        var a = await _uow.Attendances.Query()
            .Include(x => x.Employee)
            .FirstAsync(x => x.Id == id);
        return _mapper.Map<AttendanceResponseDto>(a);
    }
}
