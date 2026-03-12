using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.DTOs;
using WebDemo.Helpers;
using WebDemo.Models;

namespace WebDemo.Services
{
    public class AuthService
    {
        private readonly AppDbContext _dbContext;
        private readonly JwtTokenHelper _jwtTokenHelper;
        private readonly EmailService _emailService;
        private readonly CacheService _cacheService;

        public AuthService(AppDbContext dbContext, JwtTokenHelper jwtTokenHelper, EmailService emailService, CacheService cacheService)
        {
            _dbContext = dbContext;
            _jwtTokenHelper = jwtTokenHelper;
            _emailService = emailService;
            _cacheService = cacheService;
        }

        public async Task<ApiResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(user => user.Email == request.Email);

            if (existingUser != null)
            {
                return ApiResponseDto.Fail("Email already registered.");
            }

            User user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return ApiResponseDto.Ok("Registration successful.", new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email
            });
        }

        public async Task<ApiResponseDto> LoginAsync(LoginRequestDto request)
        {
            User? user = await _dbContext.Users.FirstOrDefaultAsync(item => item.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return ApiResponseDto.Fail("Invalid email or password.");
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            string token = _jwtTokenHelper.GenerateToken(user);

            await _cacheService.SetAsync($"session_user_{user.Id}", new
            {
                user.Id,
                user.Email,
                LoggedInAt = DateTime.UtcNow
            }, 120);

            return ApiResponseDto.Ok("Login successful.", new
            {
                Token = token,
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email
            });
        }

        public async Task<ApiResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            User? user = await _dbContext.Users.FirstOrDefaultAsync(item => item.Email == request.Email);

            if (user == null)
            {
                return ApiResponseDto.Fail("User not found.");
            }

            user.ResetToken = Guid.NewGuid().ToString();
            user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);
            await _dbContext.SaveChangesAsync();

            string emailBody = $"Your reset token is: {user.ResetToken}";
            bool emailSent = await _emailService.SendEmailAsync(user.Email, "Fundoo Notes Reset Password", emailBody);

            return ApiResponseDto.Ok("Reset token generated.", new
            {
                user.Email,
                ResetToken = user.ResetToken,
                EmailSent = emailSent
            });
        }

        public async Task<ApiResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            User? user = await _dbContext.Users.FirstOrDefaultAsync(item => item.Email == request.Email);

            if (user == null)
            {
                return ApiResponseDto.Fail("User not found.");
            }

            if (user.ResetToken != request.Token)
            {
                return ApiResponseDto.Fail("Invalid reset token.");
            }

            if (!user.ResetTokenExpiry.HasValue || user.ResetTokenExpiry.Value < DateTime.UtcNow)
            {
                return ApiResponseDto.Fail("Reset token has expired.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _dbContext.SaveChangesAsync();

            return ApiResponseDto.Ok("Password reset successful.");
        }
    }
}
