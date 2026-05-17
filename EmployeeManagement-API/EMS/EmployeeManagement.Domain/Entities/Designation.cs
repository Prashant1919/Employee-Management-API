using EmployeeManagement.Domain.Common;

namespace EmployeeManagement.Domain.Entities;

public class Designation : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public Department Department { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
