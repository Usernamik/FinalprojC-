namespace AutoService.Services.DTOs
{
    public class ServiceCatalogDto
    {
        public int Id { get; set; }
        public string ServiceCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StandardDurationMinutes { get; set; }
        public decimal BasePrice { get; set; }
        public bool IsActive { get; set; }
    }
}
