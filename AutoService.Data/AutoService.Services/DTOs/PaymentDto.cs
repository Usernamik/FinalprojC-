using System;

namespace AutoService.Services.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? TransactionNumber { get; set; }
        public int ReceivedByManagerId { get; set; }
        public string? Notes { get; set; }
    }
}
