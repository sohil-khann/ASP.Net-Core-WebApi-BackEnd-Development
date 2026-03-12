namespace WebDemo.Models
{
    public class Note
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsArchived { get; set; }
        public bool IsTrashed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public User? User { get; set; }
        public List<NoteLabel> NoteLabels { get; set; } = new List<NoteLabel>();
        public List<Collaborator> Collaborators { get; set; } = new List<Collaborator>();
        public List<Reminder> Reminders { get; set; } = new List<Reminder>();
    }
}
