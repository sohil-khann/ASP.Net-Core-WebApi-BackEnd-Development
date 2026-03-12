using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebDemo.DTOs;
using WebDemo.Helpers;
using WebDemo.Services;

namespace WebDemo.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly CacheService _cacheService;

        public SessionController(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSession()
        {
            int userId = ClaimHelper.GetUserId(User);
            string userEmail = HttpContext.Session.GetString("UserEmail") ?? "No active session";
            string loginTime = HttpContext.Session.GetString("LoginTime") ?? "No login time";
            object? cachedSession = await _cacheService.GetAsync<object>($"session_user_{userId}");

            ApiResponseDto response = ApiResponseDto.Ok("Session fetched successfully.", new
            {
                SessionEmail = userEmail,
                SessionLoginTime = loginTime,
                RedisSession = cachedSession
            });

            return Ok(response);
        }
    }
}
