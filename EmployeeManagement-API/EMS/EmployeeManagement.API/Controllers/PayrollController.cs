using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Payroll;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;

    public PayrollController(IPayrollService payrollService) => _payrollService = payrollService;

    [HttpGet]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PayrollResponseDto>>>> GetAll(
        [FromQuery] PayrollFilterDto filter)
    {
        var result = await _payrollService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<PayrollResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> GetById(int id)
    {
        var result = await _payrollService.GetByIdAsync(id);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result));
    }

    [HttpPost("generate")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> Generate([FromBody] GeneratePayrollDto dto)
    {
        var result = await _payrollService.GenerateAsync(dto);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result, "Payroll generated successfully."));
    }

    [HttpPatch("{id:int}/mark-paid")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<PayrollResponseDto>>> MarkAsPaid(int id)
    {
        var result = await _payrollService.MarkAsPaidAsync(id);
        return Ok(ApiResponse<PayrollResponseDto>.Ok(result, "Payroll marked as paid."));
    }
}
