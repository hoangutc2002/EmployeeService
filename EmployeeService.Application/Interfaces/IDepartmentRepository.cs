using EmployeeService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<Department?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<Department?> GetByCodeAsync(string code, CancellationToken ct);
        Task<List<Department>> ListAsync(CancellationToken ct);
        Task AddAsync(Department dept, CancellationToken ct);
        Task UpdateAsync(Department dept, CancellationToken ct);
        Task SoftDeleteAsync(Department dept, CancellationToken ct);
        Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken ct);
    }
}
