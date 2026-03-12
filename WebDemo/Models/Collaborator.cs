namespace WebDemo.Models
{
    public class Collaborator
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        public string CollaboratorEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Note? Note { get; set; }
    }
}
