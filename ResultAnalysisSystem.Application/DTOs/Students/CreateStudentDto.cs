using System.ComponentModel.DataAnnotations;

namespace ResultAnalysisSystem.Application.DTOs.Students;

public class CreateStudentDto
{
    [Required]
    public string MatricNumber { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required]
    public string Level { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}