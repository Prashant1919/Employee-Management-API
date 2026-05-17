using AutoMapper;
using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.DTOs.Leave;
using EmployeeManagement.Application.DTOs.Payroll;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── Employee ───────────────────────────────────────────────────────
        CreateMap<Employee, EmployeeResponseDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"))
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name))
            .ForMember(d => d.DesignationTitle, o => o.MapFrom(s => s.Designation.Title))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.EmploymentType, o => o.MapFrom(s => s.EmploymentType.ToString()));

        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<UpdateEmployeeDto, Employee>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Email, o => o.Ignore())
            .ForMember(d => d.EmployeeCode, o => o.Ignore());

        // ── Department ─────────────────────────────────────────────────────
        CreateMap<Department, DepartmentResponseDto>()
            .ForMember(d => d.EmployeeCount, o => o.MapFrom(s => s.Employees.Count(e => e.IsActive)));

        CreateMap<CreateDepartmentDto, Department>();
        CreateMap<UpdateDepartmentDto, Department>()
            .ForMember(d => d.Id, o => o.Ignore());

        // ── Designation ────────────────────────────────────────────────────
        CreateMap<Designation, DesignationResponseDto>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name));

        CreateMap<CreateDesignationDto, Designation>();
        CreateMap<UpdateDesignationDto, Designation>()
            .ForMember(d => d.Id, o => o.Ignore());

        // ── Attendance ─────────────────────────────────────────────────────
        CreateMap<Attendance, AttendanceResponseDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        // ── Leave ──────────────────────────────────────────────────────────
        CreateMap<LeaveRequest, LeaveRequestResponseDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.LeaveType, o => o.MapFrom(s => s.LeaveType.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.ApprovedByEmail, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.Email : null));

        CreateMap<LeaveBalance, LeaveBalanceItemDto>()
            .ForMember(d => d.LeaveType, o => o.MapFrom(s => s.LeaveType.ToString()))
            .ForMember(d => d.Remaining, o => o.MapFrom(s => s.TotalAllotted - s.Used));

        // ── Payroll ────────────────────────────────────────────────────────
        CreateMap<PayrollRecord, PayrollResponseDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => $"{s.Employee.FirstName} {s.Employee.LastName}"))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Employee.Department.Name))
            .ForMember(d => d.DesignationTitle, o => o.MapFrom(s => s.Employee.Designation.Title))
            .ForMember(d => d.MonthName, o => o.MapFrom(s => new DateTime(s.Year, s.Month, 1).ToString("MMMM")));
    }
}
