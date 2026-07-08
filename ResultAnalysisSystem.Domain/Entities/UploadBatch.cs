using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Domain.Entities;

public class UploadBatch
{
    public int UploadBatchId { get; set; }

    public string BatchName { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string UploadedBy { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public string Status { get; set; } = string.Empty;

    public ICollection<ResultRecord> ResultRecords { get; set; } = new List<ResultRecord>();

    public ICollection<UploadError> UploadErrors { get; set; } = new List<UploadError>();
}
