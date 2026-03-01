using EmployeeService.Application.Common;
using EmployeeService.Application.DTOs.Auth;
using EmployeeService.Application.Interfaces;
using EmployeeService.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IJwtTokenService _jwt;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IJwtTokenService jwt)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.UserName)) return BadRequest(ApiResult<string>.Fail("UserName is required."));
            if (string.IsNullOrWhiteSpace(req.Email)) return BadRequest(ApiResult<string>.Fail("Email is required."));
            if (string.IsNullOrWhiteSpace(req.Password)) return BadRequest(ApiResult<string>.Fail("Password is required."));

            var existsByEmail = await _userManager.FindByEmailAsync(req.Email.Trim());
            if (existsByEmail is not null) return BadRequest(ApiResult<string>.Fail("Email already exists."));

            var user = new AppUser
            {
                UserName = req.UserName.Trim(),
                Email = req.Email.Trim(),
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, req.Password);
            if (!result.Succeeded)
            {
                var msg = string.Join("; ", result.Errors.Select(e => e.Description));
                return BadRequest(ApiResult<string>.Fail(msg));
            }

            return Ok(ApiResult<string>.Ok("Registered."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.UserNameOrEmail)) return BadRequest(ApiResult<string>.Fail("UserNameOrEmail is required."));
            if (string.IsNullOrWhiteSpace(req.Password)) return BadRequest(ApiResult<string>.Fail("Password is required."));

            AppUser? user = await _userManager.FindByNameAsync(req.UserNameOrEmail.Trim());
            if (user is null)
            {
                user = await _userManager.FindByEmailAsync(req.UserNameOrEmail.Trim());
            }

            if (user is null) return Unauthorized(ApiResult<string>.Fail("Invalid credentials."));

            var signIn = await _signInManager.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: false);
            if (!signIn.Succeeded) return Unauthorized(ApiResult<string>.Fail("Invalid credentials."));

            var token = _jwt.CreateToken(user.Id, user.UserName ?? "", user.Email ?? "");
            return Ok(ApiResult<AuthResponse>.Ok(token));
        }
    }
}
