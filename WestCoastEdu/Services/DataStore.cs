using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WestCoastEdu.Models;

namespace WestCoastEdu.Services;

public class DataStore
{
    public List<Course> Courses { get; set; } = new();
    public List<Teacher> Teachers { get; set; } = new();
    private const string FileName = "data.json";

    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };
    

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FileName, json);
    }

    public static DataStore Load()
    {
        if (!File.Exists(FileName)) return new DataStore();
        var json = File.ReadAllText(FileName);
        return JsonSerializer.Deserialize<DataStore>(json) ?? new DataStore();
    }

    public Teacher? FindTeacherById(Guid id) => Teachers.FirstOrDefault(t => t.Id == id);
    public Course? FindCourseById(Guid id) => Courses.FirstOrDefault(c => c.Id == id);

    public IEnumerable<Course> RecommendCourses(Course baseCourse)
    {
        if (baseCourse.TeacherId is null) yield break;

        var teacher = FindTeacherById(baseCourse.TeacherId.Value);
        if (teacher == null) yield break;

        foreach (var course in Courses.Where(c => c.Id != baseCourse.Id))
        {
            var cTeacher = FindTeacherById(course.TeacherId ?? Guid.Empty);
            if (cTeacher != null && cTeacher.SubjectArea == teacher.SubjectArea)
                yield return course;
        }
    }
}
