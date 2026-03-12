using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.DTOs;
using WebDemo.Models;

namespace WebDemo.Services
{
    public class LabelService
    {
        private readonly AppDbContext _dbContext;
        private readonly NoteService _noteService;

        public LabelService(AppDbContext dbContext, NoteService noteService)
        {
            _dbContext = dbContext;
            _noteService = noteService;
        }

        public async Task<ApiResponseDto> CreateLabelAsync(int userId, CreateLabelRequestDto request)
        {
            Label label = new Label
            {
                UserId = userId,
                Name = request.Name
            };

            _dbContext.Labels.Add(label);
            await _dbContext.SaveChangesAsync();

            return ApiResponseDto.Ok("Label created successfully.", label);
        }

        public async Task<ApiResponseDto> GetLabelsAsync(int userId)
        {
            List<Label> labels = await _dbContext.Labels
                .Where(label => label.UserId == userId)
                .OrderBy(label => label.Name)
                .ToListAsync();

            return ApiResponseDto.Ok("Labels fetched successfully.", labels);
        }

        public async Task<ApiResponseDto> AssignLabelAsync(int userId, int noteId, AssignLabelRequestDto request)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);
            Label? label = await _dbContext.Labels.FirstOrDefaultAsync(item => item.Id == request.LabelId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            if (label == null)
            {
                return ApiResponseDto.Fail("Label not found.");
            }

            NoteLabel? existingLink = await _dbContext.NoteLabels
                .FirstOrDefaultAsync(item => item.NoteId == noteId && item.LabelId == request.LabelId);

            if (existingLink != null)
            {
                return ApiResponseDto.Fail("Label already assigned to this note.");
            }

            NoteLabel noteLabel = new NoteLabel
            {
                NoteId = noteId,
                LabelId = request.LabelId
            };

            _dbContext.NoteLabels.Add(noteLabel);
            await _dbContext.SaveChangesAsync();
            await _noteService.RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Label assigned successfully.", noteLabel);
        }

        public async Task<ApiResponseDto> RemoveLabelAsync(int userId, int noteId, int labelId)
        {
            NoteLabel? noteLabel = await _dbContext.NoteLabels
                .Include(item => item.Note)
                .FirstOrDefaultAsync(item => item.NoteId == noteId && item.LabelId == labelId && item.Note != null && item.Note.UserId == userId);

            if (noteLabel == null)
            {
                return ApiResponseDto.Fail("Label assignment not found.");
            }

            _dbContext.NoteLabels.Remove(noteLabel);
            await _dbContext.SaveChangesAsync();
            await _noteService.RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Label removed from note successfully.");
        }
    }
}
