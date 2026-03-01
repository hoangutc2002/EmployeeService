using EmployeeService.Application.DTOs.Departments;
using EmployeeService.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Api.Controllers
{
    [ApiController]
    [Route("api/departments")]
    [Authorize]
    public class DepartmentsController : BaseApiController
    {
        private readonly DepartmentService _service;
        private readonly ILogger<DepartmentsController> _logger;

        public DepartmentsController(
            DepartmentService service,
            ILogger<DepartmentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            try
            {
                var res = await _service.ListAsync(ct);
                if (!res.Success)
                {
                    _logger.LogWarning("Failed to get department list");
                    return BadRequest(res);
                }

                return Ok(res.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department list");
                return HandleError(ex);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Detail(Guid id, CancellationToken ct)
        {
            try
            {
                var res = await _service.GetAsync(id, ct);
                if (!res.Success)
                {
                    _logger.LogWarning("Department not found. Id: {DepartmentId}", id);
                    return NotFound(res);
                }

                return Ok(res.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department detail. Id: {DepartmentId}", id);
                return HandleError(ex);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DepartmentCreateRequest req,
            CancellationToken ct)
        {
            try
            {
                var res = await _service.CreateAsync(req, ct);
                if (!res.Success)
                {
                    _logger.LogWarning("Failed to create department. Code: {Code}", req.Code);
                    return BadRequest(res);
                }

                _logger.LogInformation("Department created successfully. Id: {DepartmentId}", res.Data.Id);

                return CreatedAtAction(
                    nameof(Detail),
                    new { id = res.Data.Id },
                    res.Data
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department");
                return HandleError(ex);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] DepartmentUpdateRequest req,
            CancellationToken ct)
        {
            try
            {
                var res = await _service.UpdateAsync(id, req, ct);
                if (!res.Success)
                {
                    _logger.LogWarning("Failed to update department. Id: {DepartmentId}", id);
                    return NotFound(res);
                }

                _logger.LogInformation("Department updated successfully. Id: {DepartmentId}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department. Id: {DepartmentId}", id);
                return HandleError(ex);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            try
            {
                var res = await _service.DeleteAsync(id, ct);
                if (!res.Success)
                {
                    _logger.LogWarning("Failed to delete department. Id: {DepartmentId}", id);
                    return NotFound(res);
                }

                _logger.LogInformation("Department deleted successfully. Id: {DepartmentId}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department. Id: {DepartmentId}", id);
                return HandleError(ex);
            }
        }
    }
}