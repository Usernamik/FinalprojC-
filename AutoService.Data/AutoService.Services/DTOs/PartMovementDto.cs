using System;

namespace AutoService.Services.DTOs
{
    public class PartMovementDto
    {
        public int Id { get; set; }
        public int PartId { get; set; }
        public string MovementType { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public int? OrderId { get; set; }
        public int ManagerId { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Notes { get; set; }
    }
}
