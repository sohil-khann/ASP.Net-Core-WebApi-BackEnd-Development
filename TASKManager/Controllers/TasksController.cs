using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using TASKManager.Data;
using TASKManager.Dtos;
using TASKManager.Models;

namespace TASKManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IDistributedCache _cache;
        private readonly ILogger<TasksController> _logger;

        public TasksController(AppDbContext dbContext, IDistributedCache cache, ILogger<TasksController> logger)
        {
            _dbContext = dbContext;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyTasks()
        {
            var userId = GetUserId();
            var cacheKey = "tasks_user_" + userId;
            string? cachedTasks = null;

            try
            {
                cachedTasks = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedTasks))
                {
                    var cachedData = JsonSerializer.Deserialize<List<TaskItem>>(cachedTasks);
                    _logger.LogInformation("Tasks returned from cache for user id {UserId}", userId);
                    return Ok(cachedData);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis cache is not available. Returning tasks from database.");
            }

            var tasks = await _dbContext.Tasks
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            };

            try
            {
                await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(tasks), cacheOptions);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not save tasks to Redis cache.");
            }

            _logger.LogInformation("Tasks returned from database for user id {UserId}", userId);

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var userId = GetUserId();

            var taskItem = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (taskItem == null)
            {
                return NotFound("Task not found.");
            }

            return Ok(taskItem);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("Title is required.");
            }

            var userId = GetUserId();

            var taskItem = new TaskItem
            {
                Title = request.Title.Trim(),
                Description = request.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _dbContext.Tasks.Add(taskItem);
            await _dbContext.SaveChangesAsync();
            await ClearTasksCache(userId);

            _logger.LogInformation("Task created. Task id: {TaskId}, User id: {UserId}", taskItem.Id, userId);

            return Ok(taskItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("Title is required.");
            }

            var userId = GetUserId();

            var taskItem = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (taskItem == null)
            {
                return NotFound("Task not found.");
            }

            taskItem.Title = request.Title.Trim();
            taskItem.Description = request.Description;
            taskItem.IsCompleted = request.IsCompleted;

            await _dbContext.SaveChangesAsync();
            await ClearTasksCache(userId);

            _logger.LogInformation("Task updated. Task id: {TaskId}, User id: {UserId}", taskItem.Id, userId);

            return Ok(taskItem);
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> CompleteTask(int id)
        {
            var userId = GetUserId();

            var taskItem = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (taskItem == null)
            {
                return NotFound("Task not found.");
            }

            taskItem.IsCompleted = true;

            await _dbContext.SaveChangesAsync();
            await ClearTasksCache(userId);

            _logger.LogInformation("Task marked completed. Task id: {TaskId}, User id: {UserId}", taskItem.Id, userId);

            return Ok(taskItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = GetUserId();

            var taskItem = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (taskItem == null)
            {
                return NotFound("Task not found.");
            }

            _dbContext.Tasks.Remove(taskItem);
            await _dbContext.SaveChangesAsync();
            await ClearTasksCache(userId);

            _logger.LogInformation("Task deleted. Task id: {TaskId}, User id: {UserId}", taskItem.Id, userId);

            return Ok(new { message = "Task deleted successfully." });
        }

        private int GetUserId()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdValue ?? "0");
        }

        private async Task ClearTasksCache(int userId)
        {
            var cacheKey = "tasks_user_" + userId;

            try
            {
                await _cache.RemoveAsync(cacheKey);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not clear Redis cache for user id {UserId}", userId);
            }
        }
    }
}
