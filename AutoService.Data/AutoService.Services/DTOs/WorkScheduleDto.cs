using System;

namespace AutoService.Services.DTOs
{
    public class WorkScheduleDto
    {
        public int Id { get; set; }
        public int? ManagerId { get; set; }
        public int? MechanicId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan ShiftStart { get; set; }
        public TimeSpan ShiftEnd { get; set; }
        public bool IsDayOff { get; set; }
        public string? Notes { get; set; }
    }
}
