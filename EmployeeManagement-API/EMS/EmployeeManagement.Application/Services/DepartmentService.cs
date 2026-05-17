using AutoMapper;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DepartmentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        var depts = await _uow.Departments.Query()
            .Include(d => d.Employees)
            .OrderBy(d => d.Name)
            .ToListAsync();
        return _mapper.Map<List<DepartmentResponseDto>>(depts);
    }

    public async Task<DepartmentResponseDto> GetByIdAsync(int id)
    {
        var dept = await _uow.Departments.Query()
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException($"Department {id} not found.");
        return _mapper.Map<DepartmentResponseDto>(dept);
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto)
    {
        if (await _uow.Departments.AnyAsync(d => d.Name == dto.Name))
            throw new InvalidOperationException("Department name already exists.");

        var dept = _mapper.Map<Department>(dto);
        await _uow.Departments.AddAsync(dept);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(dept.Id);
    }

    public async Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var dept = await _uow.Departments.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Department {id} not found.");

        if (await _uow.Departments.AnyAsync(d => d.Name == dto.Name && d.Id != id))
            throw new InvalidOperationException("Department name already exists.");

        _mapper.Map(dto, dept);
        _uow.Departments.Update(dept);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(dept.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var dept = await _uow.Departments.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Department {id} not found.");

        if (await _uow.Employees.AnyAsync(e => e.DepartmentId == id && e.IsActive))
            throw new InvalidOperationException("Cannot delete department with active employees.");

        _uow.Departments.SoftDelete(dept);
        await _uow.SaveChangesAsync();
    }
}

public class DesignationService : IDesignationService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DesignationService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<List<DesignationResponseDto>> GetAllAsync(int? departmentId = null)
    {
        var query = _uow.Designations.Query().Include(d => d.Department);
        if (departmentId.HasValue)
            query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<Domain.Entities.Designation, Department>)query.Where(d => d.DepartmentId == departmentId);

        var list = await query.OrderBy(d => d.Title).ToListAsync();
        return _mapper.Map<List<DesignationResponseDto>>(list);
    }

    public async Task<DesignationResponseDto> GetByIdAsync(int id)
    {
        var d = await _uow.Designations.Query()
            .Include(x => x.Department)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException($"Designation {id} not found.");
        return _mapper.Map<DesignationResponseDto>(d);
    }

    public async Task<DesignationResponseDto> CreateAsync(CreateDesignationDto dto)
    {
        if (!await _uow.Departments.AnyAsync(d => d.Id == dto.DepartmentId && d.IsActive))
            throw new KeyNotFoundException("Department not found.");

        var designation = _mapper.Map<Designation>(dto);
        await _uow.Designations.AddAsync(designation);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(designation.Id);
    }

    public async Task<DesignationResponseDto> UpdateAsync(int id, UpdateDesignationDto dto)
    {
        var designation = await _uow.Designations.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Designation {id} not found.");

        _mapper.Map(dto, designation);
        _uow.Designations.Update(designation);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(designation.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var designation = await _uow.Designations.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Designation {id} not found.");

        if (await _uow.Employees.AnyAsync(e => e.DesignationId == id && e.IsActive))
            throw new InvalidOperationException("Cannot delete designation with active employees.");

        _uow.Designations.SoftDelete(designation);
        await _uow.SaveChangesAsync();
    }
}
