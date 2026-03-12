    
public class Grade
{
     public Grade()
     {
         Students = new List<Student>();
     }

    public int GradeId { get; set; }
    public required string GradeName { get; set; }

    public IList<Student> Students { get; set; }
}