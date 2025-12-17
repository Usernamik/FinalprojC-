using System;

namespace AutoService.Services.DTOs
{
    public class ReportDto
    {
        public int Id { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string DataJson { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public int CreatedByManagerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
