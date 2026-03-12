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
    public class CollaboratorsController : ControllerBase
    {
        private readonly CollaboratorService _collaboratorService;

        public CollaboratorsController(CollaboratorService collaboratorService)
        {
            _collaboratorService = collaboratorService;
        }

        [HttpPost]
        public async Task<IActionResult> AddCollaborator(int noteId, AddCollaboratorRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _collaboratorService.AddCollaboratorAsync(userId, noteId, request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("{collaboratorId}")]
        public async Task<IActionResult> RemoveCollaborator(int noteId, int collaboratorId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _collaboratorService.RemoveCollaboratorAsync(userId, noteId, collaboratorId);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }
}
