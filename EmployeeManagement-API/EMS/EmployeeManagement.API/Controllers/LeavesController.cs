using System.Security.Claims;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Leave;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeavesController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeavesController(ILeaveService leaveService) => _leaveService = leaveService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<LeaveRequestResponseDto>>>> GetAll(
        [FromQuery] LeaveFilterDto filter)
    {
        var result = await _leaveService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<LeaveRequestResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<LeaveRequestResponseDto>>> GetById(int id)
    {
        var result = await _leaveService.GetByIdAsync(id);
        return Ok(ApiResponse<LeaveRequestResponseDto>.Ok(result));
    }

    [HttpGet("balance/{employeeId:int}")]
    public async Task<ActionResult<ApiResponse<LeaveBalanceResponseDto>>> GetBalance(
        int employeeId, [FromQuery] int? year)
    {
        var result = await _leaveService.GetBalanceAsync(employeeId, year ?? DateTime.UtcNow.Year);
        return Ok(ApiResponse<LeaveBalanceResponseDto>.Ok(result));
    }

    [HttpPost("apply")]
    public async Task<ActionResult<ApiResponse<LeaveRequestResponseDto>>> Apply([FromBody] ApplyLeaveDto dto)
    {
        var result = await _leaveService.ApplyAsync(dto);
        return Ok(ApiResponse<LeaveRequestResponseDto>.Ok(result, "Leave request submitted successfully."));
    }

    [HttpPut("{id:int}/approve-reject")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<LeaveRequestResponseDto>>> ApproveOrReject(
        int id, [FromBody] ApproveRejectLeaveDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _leaveService.ApproveOrRejectAsync(id, userId, dto);
        return Ok(ApiResponse<LeaveRequestResponseDto>.Ok(result, $"Leave request {dto.Status}."));
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<ApiResponse<LeaveRequestResponseDto>>> Cancel(int id, [FromQuery] int employeeId)
    {
        var result = await _leaveService.CancelAsync(id, employeeId);
        return Ok(ApiResponse<LeaveRequestResponseDto>.Ok(result, "Leave request cancelled."));
    }
}
