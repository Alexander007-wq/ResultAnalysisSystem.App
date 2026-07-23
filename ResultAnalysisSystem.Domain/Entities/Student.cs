using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }

    public string MatricNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ResultRecord> ResultRecords { get; set; } = [];
}
