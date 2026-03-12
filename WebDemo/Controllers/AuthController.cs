using Microsoft.AspNetCore.Mvc;
using WebDemo.DTOs;
using WebDemo.Services;

namespace WebDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            ApiResponseDto response = await _authService.RegisterAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            ApiResponseDto response = await _authService.LoginAsync(request);

            if (response.Success)
            {
                HttpContext.Session.SetString("UserEmail", request.Email);
                HttpContext.Session.SetString("LoginTime", DateTime.UtcNow.ToString("O"));
            }

            return response.Success ? Ok(response) : Unauthorized(response);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto request)
        {
            ApiResponseDto response = await _authService.ForgotPasswordAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDto request)
        {
            ApiResponseDto response = await _authService.ResetPasswordAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
