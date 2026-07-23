using System.ComponentModel.DataAnnotations;

namespace ResultAnalysisSystem.Application.DTOs.Courses;

public class CreateCourseDto
{
    [Required]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string CourseTitle { get; set; } = string.Empty;

    [Range(1, 10)]
    public int CreditUnit { get; set; }

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required]
    public string Level { get; set; } = string.Empty;

    [Required]
    public string Semester { get; set; } = string.Empty;

    [Range(0, 100)]
    public int? PassMark { get; set; }
}