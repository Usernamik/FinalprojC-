namespace AutoService.Services.DTOs
{
    public class PartDto
    {
        public int Id { get; set; }
        public string PartCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal QuantityInStock { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal RetailPrice { get; set; }
        public int? SupplierId { get; set; }
        public string? Location { get; set; }
    }
}
