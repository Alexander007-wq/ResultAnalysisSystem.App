namespace ResultAnalysisSystem.Application.DTOs.Courses;

public class GetCourseDto
{
    public int CourseId { get; set; }

    public string CourseCode { get; set; } = string.Empty;

    public string CourseTitle { get; set; } = string.Empty;

    public int CreditUnit { get; set; }

    public string Department { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public int? PassMark { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}