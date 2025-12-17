using System;

namespace AutoService.Services.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public int? ManagerId { get; set; }
        public int? MechanicId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsRead { get; set; }
    }
}
