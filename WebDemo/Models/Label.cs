namespace WebDemo.Models
{
    public class Label
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public User? User { get; set; }
        public List<NoteLabel> NoteLabels { get; set; } = new List<NoteLabel>();
    }
}
