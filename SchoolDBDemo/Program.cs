using Microsoft.EntityFrameworkCore.ChangeTracking;
public class Program
{
 public static void Main(string[] args)
{

using (var context = new SchoolContext())
{
    //drop and recreate database with tables 
    context.Database.EnsureDeleted();
    Console.WriteLine("Database deleted successfully");
    context.Database.EnsureCreated();
    Console.WriteLine("Database created successfully");
    //create entity objects
    var grd1 = new Grade() { GradeName = "1st Grade" };
    var std1 = new Student() {  FirstName = "Yash", LastName = "Malhotra", Grade = grd1};
Teacher tch1 = new Teacher() { FirstName = "Sam", LastName = "Altman" };
    //add entity to the context
    context.Students.Add(std1);
 //   context.Teachers.Add(tch1);
context.Teachers.Update(tch1);
    //save data to the database tables
    context.SaveChanges();

    //retrieve all the students from the database
    foreach (var s in context.Students) {
        Console.WriteLine($"First Name: {s.FirstName}, Last Name: {s.LastName}");
    }
     foreach (var s in context.Teachers) {
        Console.WriteLine($"First Name: {s.FirstName}, Last Name: {s.LastName}");
    }
}





using (var context = new SchoolContext())
{              
    context.Students.Add(new Student() { FirstName = "Bill", LastName = "Gates", Grade = new Grade() { GradeName = "2nd Grade" } });
    
    DisplayStates(context.ChangeTracker.Entries());
}



using (var context = new SchoolContext())
{
    var student = context.Students.FirstOrDefault();
    student.LastName = "Friss";
              
    DisplayStates(context.ChangeTracker.Entries());
}


using (var context = new SchoolContext())
{
    var student = context.Students.FirstOrDefault();
    context.Students.Remove(student);
    
    DisplayStates(context.ChangeTracker.Entries());
}


    using (var context = new SchoolContext())
    {
        // retrieve entity 
        var student = context.Students.FirstOrDefault();
        DisplayStates(context.ChangeTracker.Entries());
    }
}

static void DisplayStates(IEnumerable<EntityEntry> entries)
{
    foreach (var entry in entries)
    {
        Console.WriteLine($"Entity: {entry.Entity.GetType().Name}, State: {entry.State.ToString()}");
    }
}
}