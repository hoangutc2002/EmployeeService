using EmployeeService.Application.Interfaces;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace EmployeeService.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _db;

        public EmployeeRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Employees.Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<Employee?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken ct)
            => _db.Employees.FirstOrDefaultAsync(x => x.EmployeeCode == employeeCode, ct);

        public Task<Employee?> GetByEmailAsync(string email, CancellationToken ct)
            => _db.Employees.FirstOrDefaultAsync(x => x.Email == email, ct);

        public async Task<(List<Employee> Items, long Total)> ListAsync(
            int page, int pageSize, string? q, Guid? departmentId, int? status, CancellationToken ct)
        {
            var query = _db.Employees.Include(x => x.Department).AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim().ToLower();
                query = query.Where(x => x.FullName.ToLower().Contains(k) || x.EmployeeCode.ToLower().Contains(k));
            }

            if (departmentId.HasValue) query = query.Where(x => x.DepartmentId == departmentId.Value);
            if (status.HasValue) query = query.Where(x => (int)x.Status == status.Value);

            var total = await query.LongCountAsync(ct);

            var items = await query.OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task AddAsync(Employee employee, CancellationToken ct)
        {
            employee.CreatedAt = DateTimeOffset.UtcNow;
            employee.UpdatedAt = DateTimeOffset.UtcNow;

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Employee employee, CancellationToken ct)
        {
            employee.UpdatedAt = DateTimeOffset.UtcNow;
            _db.Employees.Update(employee);
            await _db.SaveChangesAsync(ct);
        }

        public async Task SoftDeleteAsync(Employee employee, CancellationToken ct)
        {
            employee.IsDeleted = true;
            employee.UpdatedAt = DateTimeOffset.UtcNow;
            _db.Employees.Update(employee);
            await _db.SaveChangesAsync(ct);
        }
        public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId, CancellationToken ct)
        {
            var query = _db.Employees
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.Email == email);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync(ct);
        }
    }
}
