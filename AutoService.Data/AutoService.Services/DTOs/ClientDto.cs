using System;

namespace AutoService.Services.DTOs
{
    public class ClientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string? Notes { get; set; }
        public decimal DiscountPercent { get; set; }
    }
}
