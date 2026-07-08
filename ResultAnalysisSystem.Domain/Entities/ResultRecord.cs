using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Domain.Entities;

public class ResultRecord
{
    public int ResultRecordId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int? UploadBatchId { get; set; }

    public decimal Score { get; set; }

    public string Grade { get; set; } = string.Empty;

    public decimal GradePoint { get; set; }

    public bool IsPass { get; set; }

    public string AcademicSession { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public string Remark { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;

    public Course Course { get; set; } = null!;

    public UploadBatch? UploadBatch { get; set; }
}
