namespace WestCoastEdu.Models;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CourseNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public int DurationWeeks { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? TeacherId { get; set; }
    public List<Student> Students { get; set; } = new();
    public List<int> Ratings { get; set; } = new();

    public double AverageRating => Ratings.Count == 0 ? 0 : Ratings.Average();

    public override string ToString()
    {
        return $"{CourseNumber} - {Title} ({StartDate:yyyy-MM-dd} → {EndDate:yyyy-MM-dd}), " +
               $"{Students.Count} studenter, Betyg: {AverageRating:F1}";
    }
}
