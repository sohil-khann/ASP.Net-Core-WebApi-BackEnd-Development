using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebDemo.DTOs;
using WebDemo.Helpers;
using WebDemo.Services;

namespace WebDemo.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/notes/{noteId}/[controller]")]
    public class RemindersController : ControllerBase
    {
        private readonly NoteService _noteService;

        public RemindersController(NoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpPost]
        public async Task<IActionResult> AddReminder(int noteId, CreateReminderRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.AddReminderAsync(userId, noteId, request);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpDelete("{reminderId}")]
        public async Task<IActionResult> DeleteReminder(int noteId, int reminderId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.DeleteReminderAsync(userId, noteId, reminderId);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }
}
