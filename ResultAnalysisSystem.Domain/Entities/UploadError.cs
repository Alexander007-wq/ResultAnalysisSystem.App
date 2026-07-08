using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Domain.Entities;

public class UploadError
{
    public int UploadErrorId { get; set; }

    public int UploadBatchId { get; set; }

    public int RowNumber { get; set; }

    public string FieldName { get; set; } = string.Empty;

    public string RawValue { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UploadBatch UploadBatch { get; set; } = null!;
}
