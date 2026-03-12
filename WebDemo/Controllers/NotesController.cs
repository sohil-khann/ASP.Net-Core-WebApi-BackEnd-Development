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
    public class NotesController : ControllerBase
    {
        private readonly NoteService _noteService;

        public NotesController(NoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNote(CreateNoteRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.CreateNoteAsync(userId, request);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNotes()
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.GetNotesAsync(userId);
            return Ok(response);
        }

        [HttpGet("{noteId}")]
        public async Task<IActionResult> GetNoteById(int noteId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.GetNoteByIdAsync(userId, noteId);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPut("{noteId}")]
        public async Task<IActionResult> UpdateNote(int noteId, UpdateNoteRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.UpdateNoteAsync(userId, noteId, request);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpDelete("{noteId}")]
        public async Task<IActionResult> DeleteNote(int noteId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.DeleteNoteAsync(userId, noteId);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPatch("{noteId}/archive")]
        public async Task<IActionResult> ArchiveNote(int noteId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.ArchiveNoteAsync(userId, noteId);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPatch("{noteId}/trash")]
        public async Task<IActionResult> TrashNote(int noteId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.TrashNoteAsync(userId, noteId);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPatch("{noteId}/recover")]
        public async Task<IActionResult> RecoverNote(int noteId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _noteService.RecoverNoteAsync(userId, noteId);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }
}
