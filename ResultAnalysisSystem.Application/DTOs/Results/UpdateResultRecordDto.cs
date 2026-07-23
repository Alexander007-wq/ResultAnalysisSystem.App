using System.ComponentModel.DataAnnotations;

namespace ResultAnalysisSystem.Application.DTOs.Results;

public class UpdateResultRecordDto
{
    [Range(0, 100)]
    public decimal Score { get; set; }

    [Required]
    public string AcademicSession { get; set; } = string.Empty;

    [Required]
    public string Semester { get; set; } = string.Empty;
}