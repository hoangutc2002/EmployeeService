using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleError(Exception ex)
        {
            return ex switch
            {
                ArgumentException => BadRequest(new { message = ex.Message }),
                InvalidOperationException => BadRequest(new { message = ex.Message }),
                KeyNotFoundException => NotFound(new { message = ex.Message }),
                UnauthorizedAccessException => Unauthorized(new { message = ex.Message }),
                _ => StatusCode(500, new { message = "Lỗi máy chủ nội bộ.", detail = ex.Message })
            };
        }
    }
}
