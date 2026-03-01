using EmployeeService.Application.Interfaces;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace EmployeeService.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _db;

        public DepartmentRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Department?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Departments.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<Department?> GetByCodeAsync(string code, CancellationToken ct)
            => _db.Departments.FirstOrDefaultAsync(x => x.Code == code, ct);

        public Task<List<Department>> ListAsync(CancellationToken ct)
            => _db.Departments.OrderBy(x => x.Code).ToListAsync(ct);

        public async Task AddAsync(Department dept, CancellationToken ct)
        {
            dept.CreatedAt = DateTimeOffset.UtcNow;
            dept.UpdatedAt = DateTimeOffset.UtcNow;

            _db.Departments.Add(dept);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Department dept, CancellationToken ct)
        {
            dept.UpdatedAt = DateTimeOffset.UtcNow;
            _db.Departments.Update(dept);
            await _db.SaveChangesAsync(ct);
        }

        public async Task SoftDeleteAsync(Department dept, CancellationToken ct)
        {
            dept.IsDeleted = true;
            dept.UpdatedAt = DateTimeOffset.UtcNow;
            _db.Departments.Update(dept);
            await _db.SaveChangesAsync(ct);
        }
        public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken ct)
        {
            var query = _db.Departments
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.Name == name);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync(ct);
        }
    }
}
