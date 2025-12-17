using System;

namespace AutoService.Services.DTOs
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public string? DocumentNumber { get; set; }
        public int CreatedByManagerId { get; set; }
    }
}
