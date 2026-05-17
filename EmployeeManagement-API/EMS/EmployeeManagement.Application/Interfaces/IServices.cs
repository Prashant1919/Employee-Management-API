using EmployeeManagement.Application.DTOs.Auth;
using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.DTOs.Leave;
using EmployeeManagement.Application.DTOs.Payroll;

namespace EmployeeManagement.Application.Interfaces;

// ── Auth ──────────────────────────────────────────────────────────────────────
public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
    Task<TokenResponseDto> RegisterAsync(RegisterDto dto);
    Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task RevokeTokenAsync(int userId);
}

// ── Employee ──────────────────────────────────────────────────────────────────
public interface IEmployeeService
{
    Task<EmployeeResponseDto> GetByIdAsync(int id);
    Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(EmployeeFilterDto filter);
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task DeleteAsync(int id);
    Task<bool> ToggleStatusAsync(int id);
}

// ── Department ────────────────────────────────────────────────────────────────
public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto> GetByIdAsync(int id);
    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto);
    Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentDto dto);
    Task DeleteAsync(int id);
}

// ── Designation ───────────────────────────────────────────────────────────────
public interface IDesignationService
{
    Task<List<DesignationResponseDto>> GetAllAsync(int? departmentId = null);
    Task<DesignationResponseDto> GetByIdAsync(int id);
    Task<DesignationResponseDto> CreateAsync(CreateDesignationDto dto);
    Task<DesignationResponseDto> UpdateAsync(int id, UpdateDesignationDto dto);
    Task DeleteAsync(int id);
}

// ── Attendance ────────────────────────────────────────────────────────────────
public interface IAttendanceService
{
    Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto);
    Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto);
    Task<PagedResponse<AttendanceResponseDto>> GetAllAsync(AttendanceFilterDto filter);
    Task<AttendanceResponseDto?> GetTodayAttendanceAsync(int employeeId);
    Task BulkMarkAttendanceAsync(BulkAttendanceDto dto);
}

// ── Leave ─────────────────────────────────────────────────────────────────────
public interface ILeaveService
{
    Task<LeaveRequestResponseDto> ApplyAsync(ApplyLeaveDto dto);
    Task<LeaveRequestResponseDto> ApproveOrRejectAsync(int leaveId, int approverUserId, ApproveRejectLeaveDto dto);
    Task<LeaveRequestResponseDto> CancelAsync(int leaveId, int employeeId);
    Task<PagedResponse<LeaveRequestResponseDto>> GetAllAsync(LeaveFilterDto filter);
    Task<LeaveRequestResponseDto> GetByIdAsync(int id);
    Task<LeaveBalanceResponseDto> GetBalanceAsync(int employeeId, int year);
}

// ── Payroll ───────────────────────────────────────────────────────────────────
public interface IPayrollService
{
    Task<PayrollResponseDto> GenerateAsync(GeneratePayrollDto dto);
    Task<PagedResponse<PayrollResponseDto>> GetAllAsync(PayrollFilterDto filter);
    Task<PayrollResponseDto> GetByIdAsync(int id);
    Task<PayrollResponseDto> MarkAsPaidAsync(int payrollId);
}
