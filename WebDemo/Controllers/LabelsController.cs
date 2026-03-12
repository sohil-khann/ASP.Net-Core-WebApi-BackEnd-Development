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
    public class LabelsController : ControllerBase
    {
        private readonly LabelService _labelService;

        public LabelsController(LabelService labelService)
        {
            _labelService = labelService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLabel(CreateLabelRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _labelService.CreateLabelAsync(userId, request);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetLabels()
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _labelService.GetLabelsAsync(userId);
            return Ok(response);
        }

        [HttpPost("/api/notes/{noteId}/labels")]
        public async Task<IActionResult> AssignLabel(int noteId, AssignLabelRequestDto request)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _labelService.AssignLabelAsync(userId, noteId, request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("/api/notes/{noteId}/labels/{labelId}")]
        public async Task<IActionResult> RemoveLabel(int noteId, int labelId)
        {
            int userId = ClaimHelper.GetUserId(User);
            ApiResponseDto response = await _labelService.RemoveLabelAsync(userId, noteId, labelId);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }
}
