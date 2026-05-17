using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities;

public class LeaveBalance : BaseEntity
{
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public int Year { get; set; }
    public int TotalAllotted { get; set; }
    public int Used { get; set; }
    public int Remaining => TotalAllotted - Used;

    // Navigation
    public Employee Employee { get; set; } = null!;
}
