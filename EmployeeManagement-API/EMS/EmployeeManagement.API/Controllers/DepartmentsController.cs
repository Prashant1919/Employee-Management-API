using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
        => _departmentService = departmentService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DepartmentResponseDto>>>> GetAll()
    {
        var result = await _departmentService.GetAllAsync();
        return Ok(ApiResponse<List<DepartmentResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> GetById(int id)
    {
        var result = await _departmentService.GetByIdAsync(id);
        return Ok(ApiResponse<DepartmentResponseDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> Create([FromBody] CreateDepartmentDto dto)
    {
        var result = await _departmentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<DepartmentResponseDto>.Ok(result, "Department created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DepartmentResponseDto>>> Update(int id, [FromBody] UpdateDepartmentDto dto)
    {
        var result = await _departmentService.UpdateAsync(id, dto);
        return Ok(ApiResponse<DepartmentResponseDto>.Ok(result, "Department updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _departmentService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Department deleted successfully."));
    }
}

// ── Designations Controller ───────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DesignationsController : ControllerBase
{
    private readonly IDesignationService _designationService;

    public DesignationsController(IDesignationService designationService)
        => _designationService = designationService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DesignationResponseDto>>>> GetAll([FromQuery] int? departmentId)
    {
        var result = await _designationService.GetAllAsync(departmentId);
        return Ok(ApiResponse<List<DesignationResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> GetById(int id)
    {
        var result = await _designationService.GetByIdAsync(id);
        return Ok(ApiResponse<DesignationResponseDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> Create([FromBody] CreateDesignationDto dto)
    {
        var result = await _designationService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<DesignationResponseDto>.Ok(result, "Designation created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DesignationResponseDto>>> Update(int id, [FromBody] UpdateDesignationDto dto)
    {
        var result = await _designationService.UpdateAsync(id, dto);
        return Ok(ApiResponse<DesignationResponseDto>.Ok(result, "Designation updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _designationService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Designation deleted successfully."));
    }
}
