namespace EduTrackAPI.Models;

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; } // Matches Student.cs

    public int CourseId { get; set; }
    public Course? Course { get; set; }   // Matches Course.cs
}