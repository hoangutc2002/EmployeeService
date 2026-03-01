using EmployeeService.Application.Common;
using EmployeeService.Application.DTOs.Departments;
using EmployeeService.Application.DTOs.Employees;
using EmployeeService.Application.Interfaces;
using EmployeeService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IDepartmentRepository _departmentRepo;
        private readonly ICacheService _cache;

        private static string CacheKeyEmployee(Guid id) => $"employee:id:{id}";
        private static string CacheKeyList(int page, int pageSize, string? q, Guid? departmentId, int? status)
            => $"employee:list:p{page}:s{pageSize}:q{q}:d{departmentId}:st{status}";

        public EmployeeService(IEmployeeRepository employeeRepo, IDepartmentRepository departmentRepo, ICacheService cache)
        {
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;
            _cache = cache;
        }

        public async Task<ApiResult<EmployeeResponse>> GetAsync(Guid id, CancellationToken ct)
        {
            var key = CacheKeyEmployee(id);
            var cached = await _cache.GetAsync<EmployeeResponse>(key, ct);
            if (cached is not null) return ApiResult<EmployeeResponse>.Ok(cached);

            var e = await _employeeRepo.GetByIdAsync(id, ct);
            if (e is null) return ApiResult<EmployeeResponse>.Fail("Employee not found.");

            var data = MapToResponse(e);
            await _cache.SetAsync(key, data, TimeSpan.FromMinutes(10), ct);

            return ApiResult<EmployeeResponse>.Ok(data);
        }

        public async Task<ApiResult<PagedResult<EmployeeResponse>>> ListAsync(
            int page, int pageSize, string? q, Guid? departmentId, int? status, CancellationToken ct)
        {
            page = page <= 0 ? 1 : page;
            pageSize = pageSize <= 0 ? 10 : pageSize;
            if (pageSize > 100) pageSize = 100;

            var listKey = CacheKeyList(page, pageSize, q, departmentId, status);
            var cached = await _cache.GetAsync<PagedResult<EmployeeResponse>>(listKey, ct);
            if (cached is not null) return ApiResult<PagedResult<EmployeeResponse>>.Ok(cached);

            var (items, total) = await _employeeRepo.ListAsync(page, pageSize, q, departmentId, status, ct);

            var result = new PagedResult<EmployeeResponse>
            {
                Page = page,
                PageSize = pageSize,
                Total = total,
                Items = items.Select(MapToResponse).ToList()
            };

            await _cache.SetAsync(listKey, result, TimeSpan.FromSeconds(30), ct);

            return ApiResult<PagedResult<EmployeeResponse>>.Ok(result);
        }

        public async Task<ApiResult<EmployeeResponse>> CreateAsync(EmployeeCreateRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.EmployeeCode)) return ApiResult<EmployeeResponse>.Fail("EmployeeCode is required.");
            if (string.IsNullOrWhiteSpace(req.FullName)) return ApiResult<EmployeeResponse>.Fail("FullName is required.");

            var dept = await _departmentRepo.GetByIdAsync(req.DepartmentId, ct);
            if (dept is null) return ApiResult<EmployeeResponse>.Fail("DepartmentId not found.");

            var code = req.EmployeeCode.Trim();
            var codeExists = await _employeeRepo.GetByEmployeeCodeAsync(code, ct);
            if (codeExists is not null) return ApiResult<EmployeeResponse>.Fail("EmployeeCode already exists.");

            if (!string.IsNullOrWhiteSpace(req.Email))
            {
                var email = req.Email.Trim();
                var emailExists = await _employeeRepo.ExistsByEmailAsync(email, null, ct);
                if (emailExists)
                    return ApiResult<EmployeeResponse>.Fail("Email already exists.");
            }

            var e = new Employee
            {
                EmployeeCode = code,
                FullName = req.FullName.Trim(),
                DepartmentId = req.DepartmentId,
                Phone = req.Phone?.Trim(),
                Address = req.Address?.Trim(),
                Email = req.Email?.Trim(),
                Status = req.Status
            };

            await _employeeRepo.AddAsync(e, ct);
            e.Department = dept;

            var data = MapToResponse(e);

            await _cache.RemoveAsync("employee:list", ct); // best-effort
            return ApiResult<EmployeeResponse>.Ok(data);
        }

        public async Task<ApiResult<EmployeeResponse>> UpdateAsync(Guid id, EmployeeUpdateRequest req, CancellationToken ct)
        {
            var e = await _employeeRepo.GetByIdAsync(id, ct);
            if (e is null) return ApiResult<EmployeeResponse>.Fail("Employee not found.");

            if (string.IsNullOrWhiteSpace(req.FullName)) return ApiResult<EmployeeResponse>.Fail("FullName is required.");

            var dept = await _departmentRepo.GetByIdAsync(req.DepartmentId, ct);
            if (dept is null) return ApiResult<EmployeeResponse>.Fail("DepartmentId not found.");

            if (!string.IsNullOrWhiteSpace(req.Email))
            {
                var email = req.Email.Trim();
                var emailExists = await _employeeRepo.ExistsByEmailAsync(email, e.Id, ct);
                if (emailExists)
                    return ApiResult<EmployeeResponse>.Fail("Email already exists.");
            }

            e.FullName = req.FullName.Trim();
            e.DepartmentId = req.DepartmentId;
            e.Phone = req.Phone?.Trim();
            e.Address = req.Address?.Trim();
            e.Email = req.Email?.Trim();
            e.Status = req.Status;
            e.UpdatedAt = DateTimeOffset.UtcNow;

            await _employeeRepo.UpdateAsync(e, ct);
            e.Department = dept;

            var data = MapToResponse(e);

            await _cache.RemoveAsync(CacheKeyEmployee(id), ct);
            return ApiResult<EmployeeResponse>.Ok(data);
        }

        public async Task<ApiResult<string>> DeleteAsync(Guid id, CancellationToken ct)
        {
            var e = await _employeeRepo.GetByIdAsync(id, ct);
            if (e is null) return ApiResult<string>.Fail("Employee not found.");

            await _employeeRepo.SoftDeleteAsync(e, ct);

            await _cache.RemoveAsync(CacheKeyEmployee(id), ct);
            return ApiResult<string>.Ok("Deleted.");
        }

        private static EmployeeResponse MapToResponse(Employee e)
        {
            return new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                Department = e.Department is null ? null : new DepartmentResponse
                {
                    Id = e.Department.Id,
                    Code = e.Department.Code,
                    Name = e.Department.Name
                },
                Phone = e.Phone,
                Address = e.Address,
                Email = e.Email,
                Status = e.Status,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            };
        }
    }
}
