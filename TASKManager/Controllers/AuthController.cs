using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TASKManager.Data;
using TASKManager.Dtos;
using TASKManager.Helpers;
using TASKManager.Models;

namespace TASKManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly JwtHelper _jwtHelper;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext dbContext, JwtHelper jwtHelper, ILogger<AuthController> logger)
        {
            _dbContext = dbContext;
            _jwtHelper = jwtHelper;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Username and password are required.");
            }

            var userExists = await _dbContext.Users.AnyAsync(x => x.Username == request.Username);

            if (userExists)
            {
                return BadRequest("Username already exists.");
            }

            var role = request.Role == "Admin" ? "Admin" : "User";

            var user = new User
            {
                Username = request.Username.Trim(),
                PasswordHash = PasswordHelper.HashPassword(request.Password),
                Role = role
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("New user registered: {Username}", user.Username);

            return Ok(new
            {
                message = "User registered successfully.",
                user.Id,
                user.Username,
                user.Role
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Username == request.Username);

            if (user == null || !PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid login attempt for username: {Username}", request.Username);
                return Unauthorized("Invalid username or password.");
            }

            var token = _jwtHelper.CreateToken(user);

            _logger.LogInformation("User logged in: {Username}", user.Username);

            return Ok(new
            {
                message = "Login successful.",
                token,
                user.Id,
                user.Username,
                user.Role
            });
        }
    }
}
