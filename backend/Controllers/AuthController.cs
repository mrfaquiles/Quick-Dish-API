using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Application.Services;
using Quick_Dish.Models;
using Quick_Dish.Requests.Auth;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            try
            {
                var user = await _authService.RegisterAsync(request);
                return Ok(new { message = "Registered successfully.", user });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _authService.LoginAsync(request);
            return user == null ? Unauthorized("Invalid credentials.") : Ok(new { message = "Logged in successfully.", user });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out." });
        }

        [HttpPost("logout-all")]
        public IActionResult LogoutAll()
        {
            return Ok(new { message = "Logged out on all devices." });
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            try
            {
                var user = await _authService.ChangePasswordAsync(request);
                if (user == null) return NotFound("User not found.");
                return Ok(new { message = "Password changed successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        [HttpGet("me/{id:long}")]
        public async Task<IActionResult> Me(long id)
        {
            var user = await _authService.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(new { user, message = "User retrieved." });
        }
    }
}
