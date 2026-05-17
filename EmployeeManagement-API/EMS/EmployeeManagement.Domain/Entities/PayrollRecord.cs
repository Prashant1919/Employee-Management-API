using EmployeeManagement.Domain.Common;

namespace EmployeeManagement.Domain.Entities;

public class PayrollRecord : BaseEntity
{
    public int EmployeeId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal HRA { get; set; }
    public decimal TransportAllowance { get; set; }
    public decimal OtherAllowances { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal PFDeduction { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int LeaveDays { get; set; }
    public bool IsPaid { get; set; } = false;
    public DateTime? PaidOn { get; set; }
    public string? Remarks { get; set; }

    // Navigation
    public Employee Employee { get; set; } = null!;
}
