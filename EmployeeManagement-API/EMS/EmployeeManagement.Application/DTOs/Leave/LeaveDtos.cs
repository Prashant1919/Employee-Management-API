using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs.Leave;

public class ApplyLeaveDto
{
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ApproveRejectLeaveDto
{
    public LeaveStatus Status { get; set; }
    public string? RejectionReason { get; set; }
}

public class LeaveRequestResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public string? ApprovedByEmail { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LeaveBalanceResponseDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public List<LeaveBalanceItemDto> Balances { get; set; } = new();
}

public class LeaveBalanceItemDto
{
    public string LeaveType { get; set; } = string.Empty;
    public int TotalAllotted { get; set; }
    public int Used { get; set; }
    public int Remaining { get; set; }
}

public class LeaveFilterDto
{
    public int? EmployeeId { get; set; }
    public LeaveStatus? Status { get; set; }
    public LeaveType? LeaveType { get; set; }
    public int? Year { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
