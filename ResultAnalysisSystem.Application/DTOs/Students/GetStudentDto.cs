namespace ResultAnalysisSystem.Application.DTOs.Students;

public class GetStudentDto
{
    public int StudentId { get; set; }

    public string MatricNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string Department { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}