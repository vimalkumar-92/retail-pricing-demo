using System;

namespace Pricing.Domain
{
    public class UploadJob
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Processing, Completed, Failed
        public int TotalRecords { get; set; }
        public int ProcessedRecords { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
    }
}
