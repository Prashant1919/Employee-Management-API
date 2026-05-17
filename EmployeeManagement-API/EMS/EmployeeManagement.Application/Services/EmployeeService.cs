using AutoMapper;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public EmployeeService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<EmployeeResponseDto> GetByIdAsync(int id)
    {
        var employee = await _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        return _mapper.Map<EmployeeResponseDto>(employee);
    }

    public async Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(EmployeeFilterDto filter)
    {
        var query = _uow.Employees.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(search) ||
                e.LastName.ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search) ||
                e.EmployeeCode.ToLower().Contains(search));
        }

        if (filter.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == filter.DepartmentId);

        if (filter.DesignationId.HasValue)
            query = query.Where(e => e.DesignationId == filter.DesignationId);

        if (filter.IsActive.HasValue)
            query = query.Where(e => e.IsActive == filter.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.EmploymentType) &&
            Enum.TryParse<EmploymentType>(filter.EmploymentType, out var empType))
            query = query.Where(e => e.EmploymentType == empType);

        var totalCount = await query.CountAsync();

        var employees = await query
            .OrderBy(e => e.FirstName)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResponse<EmployeeResponseDto>
        {
            Data = _mapper.Map<IEnumerable<EmployeeResponseDto>>(employees),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        if (await _uow.Employees.AnyAsync(e => e.Email == dto.Email))
            throw new InvalidOperationException("An employee with this email already exists.");

        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        if (!await _uow.Designations.AnyAsync(d => d.Id == dto.DesignationId && d.IsActive))
            throw new KeyNotFoundException("Designation not found.");

        var employee = _mapper.Map<Employee>(dto);
        employee.EmployeeCode = await GenerateEmployeeCodeAsync();

        await _uow.Employees.AddAsync(employee);
        await _uow.SaveChangesAsync();

        // Initialize leave balances for current year
        await InitializeLeaveBalancesAsync(employee.Id, DateTime.UtcNow.Year);

        return await GetByIdAsync(employee.Id);
    }

    public async Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        if (!await _uow.Designations.AnyAsync(d => d.Id == dto.DesignationId && d.IsActive))
            throw new KeyNotFoundException("Designation not found.");

        _mapper.Map(dto, employee);
        _uow.Employees.Update(employee);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(employee.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        _uow.Employees.SoftDelete(employee);
        await _uow.SaveChangesAsync();
    }

    public async Task<bool> ToggleStatusAsync(int id)
    {
        var employee = await _uow.Employees.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        employee.IsActive = !employee.IsActive;
        _uow.Employees.Update(employee);
        await _uow.SaveChangesAsync();
        return employee.IsActive;
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task<string> GenerateEmployeeCodeAsync()
    {
        var count = await _uow.Employees.CountAsync() + 1;
        return $"EMP{count:D4}";
    }

    private async Task InitializeLeaveBalancesAsync(int employeeId, int year)
    {
        var defaultBalances = new[]
        {
            new LeaveBalance { EmployeeId = employeeId, LeaveType = LeaveType.Casual,  Year = year, TotalAllotted = 12, Used = 0 },
            new LeaveBalance { EmployeeId = employeeId, LeaveType = LeaveType.Sick,    Year = year, TotalAllotted = 7,  Used = 0 },
            new LeaveBalance { EmployeeId = employeeId, LeaveType = LeaveType.Annual,  Year = year, TotalAllotted = 15, Used = 0 },
            new LeaveBalance { EmployeeId = employeeId, LeaveType = LeaveType.Unpaid,  Year = year, TotalAllotted = 0,  Used = 0 },
        };

        await _uow.LeaveBalances.AddRangeAsync(defaultBalances);
        await _uow.SaveChangesAsync();
    }
}
