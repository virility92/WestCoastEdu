namespace WestCoastEdu.Models;

public class Teacher : Person
{
    public string SubjectArea { get; set; } = "";
    public List<Guid> CourseIds { get; set; } = new();
}
