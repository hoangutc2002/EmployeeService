using EmployeeService.Application.DTOs.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EmployeeService.Api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [Authorize]
    public class EmployeesController : BaseApiController
    {
        private readonly EmployeeService.Application.Services.EmployeeService _service;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(
            EmployeeService.Application.Services.EmployeeService service,
            ILogger<EmployeesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> List(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? q = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] int? status = null,
            CancellationToken ct = default)
        {
            try
            {
                var res = await _service.ListAsync(page, pageSize, q, departmentId, status, ct);

                if (!res.Success)
                {
                    _logger.LogWarning(
                        "Failed to list employees. Page: {Page}, PageSize: {PageSize}, Query: {Query}, DepartmentId: {DepartmentId}, Status: {Status}",
                        page, pageSize, q, departmentId, status);

                    return BadRequest(res);
                }

                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error listing employees. Page: {Page}, PageSize: {PageSize}",
                    page, pageSize);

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
                    _logger.LogWarning("Employee not found. Id: {EmployeeId}", id);
                    return NotFound(res);
                }

                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employee detail. Id: {EmployeeId}", id);
                return HandleError(ex);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateRequest req, CancellationToken ct)
        {
            try
            {
                var res = await _service.CreateAsync(req, ct);

                if (!res.Success)
                {
                    _logger.LogWarning("Failed to create employee. Email: {Email}", req.Email);
                    return BadRequest(res);
                }

                _logger.LogInformation("Employee created successfully. Id: {EmployeeId}", res.Data.Id);

                return CreatedAtAction(
                    nameof(Detail),
                    new { id = res.Data.Id },
                    res.Data
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee");
                return HandleError(ex);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeUpdateRequest req, CancellationToken ct)
        {
            try
            {
                var res = await _service.UpdateAsync(id, req, ct);

                if (!res.Success)
                {
                    _logger.LogWarning("Failed to update employee. Id: {EmployeeId}", id);
                    return NotFound(res);
                }

                _logger.LogInformation("Employee updated successfully. Id: {EmployeeId}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee. Id: {EmployeeId}", id);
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
                    _logger.LogWarning("Failed to delete employee. Id: {EmployeeId}", id);
                    return NotFound(res);
                }

                _logger.LogInformation("Employee deleted successfully. Id: {EmployeeId}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee. Id: {EmployeeId}", id);
                return HandleError(ex);
            }
        }
    }
}