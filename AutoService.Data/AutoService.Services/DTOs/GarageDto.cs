namespace AutoService.Services.DTOs
{
    public class GarageDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; }
        public string Equipment { get; set; }
        public bool IsAvailable { get; set; }
        public int MaxCarsPerDay { get; set; }
    }
}
