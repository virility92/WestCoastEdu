using WestCoastEdu.Models;
using WestCoastEdu.Services;

var store = DataStore.Load();

// Här är då själva menyn och menyvalen

while (true)
{
    Console.Clear();
    Console.WriteLine("=== WestCoast Education Kursadministration ===");
    Console.WriteLine("1. Lista kurser");
    Console.WriteLine("2. Lägg till kurs");
    Console.WriteLine("3. Ta bort kurs");
    Console.WriteLine("4. Ändra kursens schema");
    Console.WriteLine("5. Lägg till lärare");
    Console.WriteLine("6. Ta bort lärare");
    Console.WriteLine("7. Lägg till elev till kurs");
    Console.WriteLine("8. Ta bort elev från kurs");
    Console.WriteLine("9. Spara & avsluta");
    Console.WriteLine("10. Sätt betyg på kurs");
    Console.WriteLine("11. Visa rekommenderade kurser");
    Console.WriteLine("12. Tilldela lärare till kurs");
    Console.Write("Val: ");

    switch (Console.ReadLine())
    {
        case "1": ListCourses(); break;
        case "2": AddCourse(); break;
        case "3": RemoveCourse(); break;
        case "4": UpdateSchedule(); break;
        case "5": AddTeacher(); break;
        case "6": RemoveTeacher(); break;
        case "7": AddStudentToCourse(); break;
        case "8": RemoveStudentFromCourse(); break;
        case "9":
            store.Save();
            Console.WriteLine("Data sparad. Hejdå!");
            return;
        case "10": RateCourse(); break;
        case "11": ShowRecommendations(); break;
        case "12": AssignTeacherToCourse(); break;
        default:
            Console.WriteLine("Felaktigt val! Tryck en tangent...");
            Console.ReadKey();
            break;
    }
}

void ListCourses()
{
    Console.Clear();
    if (store.Courses.Count == 0)
    {
        Console.WriteLine("Inga kurser registrerade.");
    }
    else
    {
        foreach (var course in store.Courses)
        {
            var teacher = store.FindTeacherById(course.TeacherId ?? Guid.Empty);
            Console.WriteLine($"{course}\n  Lärare: {teacher?.FirstName ?? "Ej tilldelad"}\n");
        }
    }
    Console.WriteLine("Tryck valfri tangent...");
    Console.ReadKey();
}

// Lägger till kurser samt tillhörande information som kan vara användbart

void AddCourse()
{
    Console.Clear();
    var course = new Course();
    Console.Write("Kursnummer: ");
    course.CourseNumber = Console.ReadLine()!;
    Console.Write("Titel: ");
    course.Title = Console.ReadLine()!;
    Console.Write("Längd (veckor): ");
    course.DurationWeeks = int.Parse(Console.ReadLine()!);
    Console.Write("Startdatum (yyyy-mm-dd): ");
    course.StartDate = DateTime.Parse(Console.ReadLine()!);
    course.EndDate = course.StartDate.AddDays(course.DurationWeeks * 7);

    if (store.Teachers.Count > 0)
    {
        Console.WriteLine("Tillgängliga lärare:");
        for (int i = 0; i < store.Teachers.Count; i++)
            Console.WriteLine($"{i + 1}. {store.Teachers[i]}");
        Console.Write("Välj lärare (nummer eller ENTER för ingen): ");
        var choice = Console.ReadLine();
        if (int.TryParse(choice, out int tIndex) && tIndex > 0 && tIndex <= store.Teachers.Count)
        {
            var teacher = store.Teachers[tIndex - 1];
            course.TeacherId = teacher.Id;
            teacher.CourseIds.Add(course.Id);
        }
    }

    store.Courses.Add(course);
    Console.WriteLine("Kurs tillagd!");
    Console.ReadKey();
}

// Metod för att ta bort en kurs

void RemoveCourse()
{
    Console.Clear();
    if (store.Courses.Count == 0) { Console.WriteLine("Inga kurser att ta bort."); Console.ReadKey(); return; }
    ListCourses();
    Console.Write("Ange kursnummer att ta bort: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber.Equals(number, StringComparison.OrdinalIgnoreCase));
    if (course != null)
    {
        store.Courses.Remove(course);
        Console.WriteLine("Kurs borttagen.");
    }
    else Console.WriteLine("Kurs ej hittad.");
    Console.ReadKey();
}

// Metod för att uppdatera en kurs schema

void UpdateSchedule()
{
    Console.Clear();
    ListCourses();
    Console.Write("Ange kursnummer att uppdatera: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber == number);
    if (course == null) { Console.WriteLine("Kurs ej hittad."); Console.ReadKey(); return; }

    Console.Write("Nytt startdatum (yyyy-mm-dd): ");
    course.StartDate = DateTime.Parse(Console.ReadLine()!);
    Console.Write("Längd i veckor: ");
    course.DurationWeeks = int.Parse(Console.ReadLine()!);
    course.EndDate = course.StartDate.AddDays(course.DurationWeeks * 7);
    Console.WriteLine("Schema uppdaterat.");
    Console.ReadKey();
}

// Metod för att lägga till lärare och längre ner här så är det då en metod för att ta bort en lärare från en kurs

void AddTeacher()
{
    Console.Clear();
    var teacher = new Teacher();
    Console.Write("Förnamn: ");
    teacher.FirstName = Console.ReadLine()!;
    Console.Write("Efternamn: ");
    teacher.LastName = Console.ReadLine()!;
    Console.Write("Kunskapsområde: ");
    teacher.SubjectArea = Console.ReadLine()!;
    store.Teachers.Add(teacher);
    Console.WriteLine("Lärare tillagd!");
    Console.ReadKey();
}

void RemoveTeacher()
{
    Console.Clear();
    if (store.Teachers.Count == 0) { Console.WriteLine("Inga lärare att ta bort."); Console.ReadKey(); return; }

    for (int i = 0; i < store.Teachers.Count; i++)
        Console.WriteLine($"{i + 1}. {store.Teachers[i]}");
    Console.Write("Välj nummer att ta bort: ");
    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= store.Teachers.Count)
    {
        store.Teachers.RemoveAt(idx - 1);
        Console.WriteLine("Lärare borttagen.");
    }
    else Console.WriteLine("Ogiltigt val.");
    Console.ReadKey();
}

void AssignTeacherToCourse()
{
    Console.Clear();

    if (store.Courses.Count == 0)
    {
        Console.WriteLine("Inga kurser registrerade! ");
        Console.ReadKey();
        return;
    }

    if (store.Teachers.Count == 0)
    {
        Console.WriteLine("Inga lärare registrerade! ");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Tillgängliga kurser:");
    for (int i = 0; i < store.Courses.Count; i++)
        Console.WriteLine($"{i + 1}. {store.Courses[i].Title} ({store.Courses[i]})");

    Console.Write("Välj kurs (nummer): ");
    if (!int.TryParse(Console.ReadLine(), out int cIndex) || cIndex < 1 || cIndex > store.Courses.Count)
    {
        Console.WriteLine("Ogiltigt val.");
        Console.ReadKey();
        return;
    }

    var course = store.Courses[cIndex - 1];

    Console.WriteLine("\n Tillgängliga lärare: ");
    for (int i = 0; i < store.Teachers.Count; i++)
        Console.WriteLine($"{i + 1}. {store.Teachers[i].FirstName} {store.Teachers[i].LastName} ({store.Teachers[i].LastName} ({store.Teachers[i].SubjectArea})");
        Console.Write("Välj lärare (nummer): ");
    if (!int.TryParse(Console.ReadLine(), out int tIndex) || tIndex < 1 || tIndex > store.Teachers.Count)
    {
        Console.WriteLine("Ogiltigt val.");
        Console.ReadKey();
        return;
    }

    var teacher = store.Teachers[tIndex - 1];
    course.TeacherId = teacher.Id;
    if (!teacher.CourseIds.Contains(course.Id))
        teacher.CourseIds.Add(course.Id);

    Console.WriteLine($"\n {teacher.FirstName} {teacher.LastName} är nu tilldelad till kursen {course.Title}!");
        Console.ReadKey();
   
}

// Metod för att lägga till samt ta bort en eller flera studenter från en kurs

void AddStudentToCourse()
{
    Console.Clear();
    ListCourses();
    Console.Write("Ange kursnummer: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber == number);
    if (course == null) { Console.WriteLine("Kurs ej hittad."); Console.ReadKey(); return; }

    var student = new Student();
    Console.Write("Förnamn: ");
    student.FirstName = Console.ReadLine()!;
    Console.Write("Efternamn: ");
    student.LastName = Console.ReadLine()!;
    Console.Write("Personnummer: ");
    student.PersonalNumber = Console.ReadLine()!;
    course.Students.Add(student);
    Console.WriteLine("Student tillagd!");
    Console.ReadKey();
}

void RemoveStudentFromCourse()
{
    Console.Clear();
    ListCourses();
    Console.Write("Ange kursnummer: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber == number);
    if (course == null || course.Students.Count == 0)
    {
        Console.WriteLine("Kurs ej hittad eller inga studenter.");
        Console.ReadKey(); return;
    }

    for (int i = 0; i < course.Students.Count; i++)
        Console.WriteLine($"{i + 1}. {course.Students[i]}");

    Console.Write("Välj student att ta bort: ");
    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= course.Students.Count)
    {
        course.Students.RemoveAt(idx - 1);
        Console.WriteLine("Student borttagen.");
    }
    else Console.WriteLine("Ogiltigt val.");
    Console.ReadKey();
}

// Metod för att kunna sätta betg på en kurs

void RateCourse()
{
    Console.Clear();
    ListCourses();
    Console.Write("Ange kursnummer att betygsätta: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber == number);
    if (course == null) { Console.WriteLine("Kurs ej hittad."); Console.ReadKey(); return; }

    Console.Write("Ange betyg (1-5): ");
    if (int.TryParse(Console.ReadLine(), out int rating) && rating >= 1 && rating <= 5)
    {
        course.Ratings.Add(rating);
        Console.WriteLine("Betyg sparat!");
    }
    else Console.WriteLine("Ogiltigt betyg.");
    Console.ReadKey();
}

// Metod för att visa rekomenderade kurser baserat på vad man kan tänkas ha för intresse

void ShowRecommendations()
{
    Console.Clear();
    ListCourses();
    Console.Write("Ange kursnummer för att visa rekommendationer: ");
    var number = Console.ReadLine();
    var course = store.Courses.FirstOrDefault(c => c.CourseNumber == number);
    if (course == null) { Console.WriteLine("Kurs ej hittad."); Console.ReadKey(); return; }

    var recommendations = store.RecommendCourses(course).ToList();
    if (recommendations.Count == 0)
    {
        Console.WriteLine("Inga rekommendationer hittades.");
    }
    else
    {
        Console.WriteLine("Rekommenderade kurser:");
        foreach (var rec in recommendations)
            Console.WriteLine($"- {rec.Title} ({rec.CourseNumber})");
    }
    Console.ReadKey();
}
