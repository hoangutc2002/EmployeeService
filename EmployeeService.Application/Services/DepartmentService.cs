using EmployeeService.Application.Common;
using EmployeeService.Application.DTOs.Departments;
using EmployeeService.Application.Interfaces;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Application.Services
{
    public class DepartmentService
    {
        private readonly IDepartmentRepository _repo;
        private readonly ICacheService _cache;

        private static string CacheDepartmentKey(Guid id) => $"department:id:{id}";

        public DepartmentService(IDepartmentRepository repo, ICacheService cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public async Task<ApiResult<List<DepartmentResponse>>> ListAsync(CancellationToken ct)
        {
            var items = await _repo.ListAsync(ct);

            var data = items.Select(MapToResponse).ToList();

            return ApiResult<List<DepartmentResponse>>.Ok(data);
        }

        public async Task<ApiResult<DepartmentResponse>> GetAsync(Guid id, CancellationToken ct)
        {
            var key = CacheDepartmentKey(id);

            var cached = await _cache.GetAsync<DepartmentResponse>(key, ct);
            if (cached is not null)
                return ApiResult<DepartmentResponse>.Ok(cached);

            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null)
                return ApiResult<DepartmentResponse>.Fail("Department not found.");

            var data = MapToResponse(entity);

            await _cache.SetAsync(key, data, TimeSpan.FromMinutes(10), ct);

            return ApiResult<DepartmentResponse>.Ok(data);
        }

        public async Task<ApiResult<DepartmentResponse>> CreateAsync(
            DepartmentCreateRequest req,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Code))
                return ApiResult<DepartmentResponse>.Fail("Code is required.");

            if (string.IsNullOrWhiteSpace(req.Name))
                return ApiResult<DepartmentResponse>.Fail("Name is required.");

            var code = req.Code.Trim();
            var name = req.Name.Trim();

            var existsCode = await _repo.GetByCodeAsync(code, ct);
            if (existsCode is not null)
                return ApiResult<DepartmentResponse>.Fail("Department code already exists.");

            var existsName = await _repo.ExistsByNameAsync(name, null, ct);
            if (existsName)
                return ApiResult<DepartmentResponse>.Fail("Department name already exists.");

            var dept = new Department
            {
                Code = code,
                Name = name,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _repo.AddAsync(dept, ct);

            return ApiResult<DepartmentResponse>.Ok(MapToResponse(dept));
        }

        public async Task<ApiResult<DepartmentResponse>> UpdateAsync(
            Guid id,
            DepartmentUpdateRequest req,
            CancellationToken ct)
        {
            var department = await _repo.GetByIdAsync(id, ct);
            if (department is null)
                return ApiResult<DepartmentResponse>.Fail("Department not found.");

            if (!string.IsNullOrWhiteSpace(req.Name))
            {
                var name = req.Name.Trim();

                var isDuplicate = await _repo.ExistsByNameAsync(name, id, ct);
                if (isDuplicate)
                    return ApiResult<DepartmentResponse>.Fail("Department name already exists.");

                department.Name = name;
            }

            department.UpdatedAt = DateTimeOffset.UtcNow;

            await _repo.UpdateAsync(department, ct);

            await _cache.RemoveAsync(CacheDepartmentKey(id), ct);

            return ApiResult<DepartmentResponse>.Ok(MapToResponse(department));
        }
        public async Task<ApiResult<string>> DeleteAsync(Guid id, CancellationToken ct)
        {
            var department = await _repo.GetByIdAsync(id, ct);
            if (department is null)
                return ApiResult<string>.Fail("Department not found.");

            await _repo.SoftDeleteAsync(department, ct);

            await _cache.RemoveAsync(CacheDepartmentKey(id), ct);

            return ApiResult<string>.Ok("Deleted successfully.");
        }
        private static DepartmentResponse MapToResponse(Department e)
        {
            return new DepartmentResponse
            {
                Id = e.Id,
                Code = e.Code,
                Name = e.Name
            };
        }
    }
}