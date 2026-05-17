using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace EmployeeManagement.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    private IGenericRepository<Employee>? _employees;
    private IGenericRepository<Department>? _departments;
    private IGenericRepository<Designation>? _designations;
    private IGenericRepository<User>? _users;
    private IGenericRepository<Attendance>? _attendances;
    private IGenericRepository<LeaveRequest>? _leaveRequests;
    private IGenericRepository<LeaveBalance>? _leaveBalances;
    private IGenericRepository<PayrollRecord>? _payrollRecords;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IGenericRepository<Employee> Employees
        => _employees ??= new GenericRepository<Employee>(_context);

    public IGenericRepository<Department> Departments
        => _departments ??= new GenericRepository<Department>(_context);

    public IGenericRepository<Designation> Designations
        => _designations ??= new GenericRepository<Designation>(_context);

    public IGenericRepository<User> Users
        => _users ??= new GenericRepository<User>(_context);

    public IGenericRepository<Attendance> Attendances
        => _attendances ??= new GenericRepository<Attendance>(_context);

    public IGenericRepository<LeaveRequest> LeaveRequests
        => _leaveRequests ??= new GenericRepository<LeaveRequest>(_context);

    public IGenericRepository<LeaveBalance> LeaveBalances
        => _leaveBalances ??= new GenericRepository<LeaveBalance>(_context);

    public IGenericRepository<PayrollRecord> PayrollRecords
        => _payrollRecords ??= new GenericRepository<PayrollRecord>(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => _transaction = await _context.Database.BeginTransactionAsync();

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
