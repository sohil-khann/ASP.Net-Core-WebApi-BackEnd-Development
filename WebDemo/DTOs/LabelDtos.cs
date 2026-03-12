namespace WebDemo.DTOs
{
    public class CreateLabelRequestDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class AssignLabelRequestDto
    {
        public int LabelId { get; set; }
    }
}
