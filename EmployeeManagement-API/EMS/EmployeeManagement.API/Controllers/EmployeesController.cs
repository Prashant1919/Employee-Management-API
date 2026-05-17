using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService) => _employeeService = employeeService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<EmployeeResponseDto>>>> GetAll(
        [FromQuery] EmployeeFilterDto filter)
    {
        var result = await _employeeService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResponse<EmployeeResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> GetById(int id)
    {
        var result = await _employeeService.GetByIdAsync(id);
        return Ok(ApiResponse<EmployeeResponseDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Create([FromBody] CreateEmployeeDto dto)
    {
        var result = await _employeeService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<EmployeeResponseDto>.Ok(result, "Employee created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _employeeService.UpdateAsync(id, dto);
        return Ok(ApiResponse<EmployeeResponseDto>.Ok(result, "Employee updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _employeeService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Employee deleted successfully."));
    }

    [HttpPatch("{id:int}/toggle-status")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<string>>> ToggleStatus(int id)
    {
        var isActive = await _employeeService.ToggleStatusAsync(id);
        return Ok(ApiResponse<string>.Ok(isActive ? "Employee activated." : "Employee deactivated."));
    }
}
