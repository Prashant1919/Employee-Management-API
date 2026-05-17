using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
        => _attendanceService = attendanceService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<AttendanceResponseDto>>>> GetAll(
        [FromQuery] AttendanceFilterDto filter)
    {
        var result = await _attendanceService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<AttendanceResponseDto>>.Ok(result));
    }

    [HttpGet("today/{employeeId:int}")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto?>>> GetTodayAttendance(int employeeId)
    {
        var result = await _attendanceService.GetTodayAttendanceAsync(employeeId);
        return Ok(ApiResponse<AttendanceResponseDto?>.Ok(result));
    }

    [HttpPost("check-in")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto>>> CheckIn([FromBody] CheckInDto dto)
    {
        var result = await _attendanceService.CheckInAsync(dto);
        return Ok(ApiResponse<AttendanceResponseDto>.Ok(result, "Check-in recorded."));
    }

    [HttpPost("check-out")]
    public async Task<ActionResult<ApiResponse<AttendanceResponseDto>>> CheckOut([FromBody] CheckOutDto dto)
    {
        var result = await _attendanceService.CheckOutAsync(dto);
        return Ok(ApiResponse<AttendanceResponseDto>.Ok(result, "Check-out recorded."));
    }

    [HttpPost("bulk-mark")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<string>>> BulkMark([FromBody] BulkAttendanceDto dto)
    {
        await _attendanceService.BulkMarkAttendanceAsync(dto);
        return Ok(ApiResponse<string>.Ok("Attendance marked for all employees."));
    }
}
