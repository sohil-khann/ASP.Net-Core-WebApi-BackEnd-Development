using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.DTOs;
using WebDemo.Models;

namespace WebDemo.Services
{
    public class NoteService
    {
        private readonly AppDbContext _dbContext;
        private readonly CacheService _cacheService;

        public NoteService(AppDbContext dbContext, CacheService cacheService)
        {
            _dbContext = dbContext;
            _cacheService = cacheService;
        }

        public async Task<ApiResponseDto> CreateNoteAsync(int userId, CreateNoteRequestDto request)
        {
            Note note = new Note
            {
                UserId = userId,
                Title = request.Title,
                Description = request.Description
            };

            _dbContext.Notes.Add(note);
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note created successfully.", note);
        }

        public async Task<ApiResponseDto> GetNotesAsync(int userId)
        {
            string cacheKey = $"notes_user_{userId}";
            List<Note>? cachedNotes = await _cacheService.GetAsync<List<Note>>(cacheKey);

            if (cachedNotes != null)
            {
                return ApiResponseDto.Ok("Notes fetched from cache.", cachedNotes);
            }

            List<Note> notes = await _dbContext.Notes
                .Include(note => note.Reminders)
                .Include(note => note.Collaborators)
                .Include(note => note.NoteLabels)
                .ThenInclude(noteLabel => noteLabel.Label)
                .Where(note => note.UserId == userId)
                .OrderByDescending(note => note.CreatedAt)
                .ToListAsync();

            await _cacheService.SetAsync(cacheKey, notes, 30);

            return ApiResponseDto.Ok("Notes fetched successfully.", notes);
        }

        public async Task<ApiResponseDto> GetNoteByIdAsync(int userId, int noteId)
        {
            Note? note = await FindOwnedNoteAsync(userId, noteId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            return ApiResponseDto.Ok("Note fetched successfully.", note);
        }

        public async Task<ApiResponseDto> UpdateNoteAsync(int userId, int noteId, UpdateNoteRequestDto request)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            note.Title = request.Title;
            note.Description = request.Description;
            note.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note updated successfully.", note);
        }

        public async Task<ApiResponseDto> DeleteNoteAsync(int userId, int noteId)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            _dbContext.Notes.Remove(note);
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note deleted successfully.");
        }

        public async Task<ApiResponseDto> ArchiveNoteAsync(int userId, int noteId)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            note.IsArchived = true;
            note.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note archived successfully.", note);
        }

        public async Task<ApiResponseDto> TrashNoteAsync(int userId, int noteId)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            note.IsTrashed = true;
            note.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note moved to trash successfully.", note);
        }

        public async Task<ApiResponseDto> RecoverNoteAsync(int userId, int noteId)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            note.IsTrashed = false;
            note.IsArchived = false;
            note.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Note recovered successfully.", note);
        }

        public async Task<ApiResponseDto> AddReminderAsync(int userId, int noteId, CreateReminderRequestDto request)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            Reminder reminder = new Reminder
            {
                NoteId = noteId,
                ReminderTime = request.ReminderTime
            };

            _dbContext.Reminders.Add(reminder);
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Reminder added successfully.", reminder);
        }

        public async Task<ApiResponseDto> DeleteReminderAsync(int userId, int noteId, int reminderId)
        {
            Reminder? reminder = await _dbContext.Reminders
                .Include(item => item.Note)
                .FirstOrDefaultAsync(item => item.Id == reminderId && item.NoteId == noteId && item.Note != null && item.Note.UserId == userId);

            if (reminder == null)
            {
                return ApiResponseDto.Fail("Reminder not found.");
            }

            _dbContext.Reminders.Remove(reminder);
            await _dbContext.SaveChangesAsync();
            await RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Reminder deleted successfully.");
        }

        public async Task<Note?> FindOwnedNoteAsync(int userId, int noteId)
        {
            return await _dbContext.Notes
                .Include(note => note.Reminders)
                .Include(note => note.Collaborators)
                .Include(note => note.NoteLabels)
                .ThenInclude(noteLabel => noteLabel.Label)
                .FirstOrDefaultAsync(note => note.Id == noteId && note.UserId == userId);
        }

        public async Task RefreshNotesCacheAsync(int userId)
        {
            await _cacheService.RemoveAsync($"notes_user_{userId}");
        }
    }
}
