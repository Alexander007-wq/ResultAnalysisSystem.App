using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Domain.Entities;

public class Course
{
    public int CourseId { get; set; }

    public string CourseCode { get; set; } = string.Empty;

    public string CourseTitle { get; set; } = string.Empty;

    public int CreditUnit { get; set; }

    public string Department { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public int? PassMark { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ResultRecord> ResultRecords { get; set; } = new List<ResultRecord>();
}
