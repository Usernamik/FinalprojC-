using System;

namespace AutoService.Services.DTOs
{
    public class ClientCarDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string? VIN { get; set; }
        public string? Color { get; set; }
        public decimal? Mileage { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string? Notes { get; set; }
    }
}
