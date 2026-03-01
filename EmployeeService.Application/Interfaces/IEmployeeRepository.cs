using EmployeeService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<Employee?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken ct);
        Task<Employee?> GetByEmailAsync(string email, CancellationToken ct);

        Task<(List<Employee> Items, long Total)> ListAsync(
            int page, int pageSize, string? q, Guid? departmentId, int? status, CancellationToken ct);

        Task AddAsync(Employee employee, CancellationToken ct);
        Task UpdateAsync(Employee employee, CancellationToken ct);
        Task SoftDeleteAsync(Employee employee, CancellationToken ct);
        Task<bool> ExistsByEmailAsync(string email, Guid? excludeId, CancellationToken ct);
    }
}
