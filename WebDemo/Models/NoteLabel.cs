namespace WebDemo.Models
{
    public class NoteLabel
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        public int LabelId { get; set; }
        public Note? Note { get; set; }
        public Label? Label { get; set; }
    }
}
