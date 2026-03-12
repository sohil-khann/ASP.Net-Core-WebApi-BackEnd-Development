using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.DTOs;
using WebDemo.Models;

namespace WebDemo.Services
{
    public class CollaboratorService
    {
        private readonly AppDbContext _dbContext;
        private readonly EmailService _emailService;
        private readonly NoteService _noteService;

        public CollaboratorService(AppDbContext dbContext, EmailService emailService, NoteService noteService)
        {
            _dbContext = dbContext;
            _emailService = emailService;
            _noteService = noteService;
        }

        public async Task<ApiResponseDto> AddCollaboratorAsync(int userId, int noteId, AddCollaboratorRequestDto request)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(item => item.Id == noteId && item.UserId == userId);

            if (note == null)
            {
                return ApiResponseDto.Fail("Note not found.");
            }

            Collaborator? existingCollaborator = await _dbContext.Collaborators
                .FirstOrDefaultAsync(item => item.NoteId == noteId && item.CollaboratorEmail == request.CollaboratorEmail);

            if (existingCollaborator != null)
            {
                return ApiResponseDto.Fail("Collaborator already added.");
            }

            Collaborator collaborator = new Collaborator
            {
                NoteId = noteId,
                CollaboratorEmail = request.CollaboratorEmail
            };

            _dbContext.Collaborators.Add(collaborator);
            await _dbContext.SaveChangesAsync();

            string emailBody = $"You have been invited to collaborate on note: {note.Title}";
            bool emailSent = await _emailService.SendEmailAsync(request.CollaboratorEmail, "Fundoo Notes Collaboration Invite", emailBody);

            await _noteService.RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Collaborator added successfully.", new
            {
                collaborator.Id,
                collaborator.NoteId,
                collaborator.CollaboratorEmail,
                EmailSent = emailSent
            });
        }

        public async Task<ApiResponseDto> RemoveCollaboratorAsync(int userId, int noteId, int collaboratorId)
        {
            Collaborator? collaborator = await _dbContext.Collaborators
                .Include(item => item.Note)
                .FirstOrDefaultAsync(item => item.Id == collaboratorId && item.NoteId == noteId && item.Note != null && item.Note.UserId == userId);

            if (collaborator == null)
            {
                return ApiResponseDto.Fail("Collaborator not found.");
            }

            _dbContext.Collaborators.Remove(collaborator);
            await _dbContext.SaveChangesAsync();
            await _noteService.RefreshNotesCacheAsync(userId);

            return ApiResponseDto.Ok("Collaborator removed successfully.");
        }
    }
}
