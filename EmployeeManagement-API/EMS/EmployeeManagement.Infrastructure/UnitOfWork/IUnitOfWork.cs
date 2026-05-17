using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Repositories;

namespace EmployeeManagement.Infrastructure.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Employee> Employees { get; }
    IGenericRepository<Department> Departments { get; }
    IGenericRepository<Designation> Designations { get; }
    IGenericRepository<User> Users { get; }
    IGenericRepository<Attendance> Attendances { get; }
    IGenericRepository<LeaveRequest> LeaveRequests { get; }
    IGenericRepository<LeaveBalance> LeaveBalances { get; }
    IGenericRepository<PayrollRecord> PayrollRecords { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
