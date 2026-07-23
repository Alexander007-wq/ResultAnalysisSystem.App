namespace ResultAnalysisSystem.Application.DTOs.Results;

public class GetResultRecordDto
{
    public int ResultRecordId { get; set; }

    public int StudentId { get; set; }

    public string MatricNumber { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public int CourseId { get; set; }

    public string CourseCode { get; set; } = string.Empty;

    public string CourseTitle { get; set; } = string.Empty;

    public decimal Score { get; set; }

    public string Grade { get; set; } = string.Empty;

    public decimal GradePoint { get; set; }

    public bool IsPass { get; set; }

    public string Remark { get; set; } = string.Empty;

    public string AcademicSession { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}