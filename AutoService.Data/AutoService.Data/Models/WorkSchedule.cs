using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("WorkSchedules")]
    public class WorkSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WorkScheduleId { get; set; }

        [ForeignKey("Manager")]
        [Display(Name = "Менеджер")]
        public int? ManagerId { get; set; }

        [ForeignKey("Mechanic")]
        [Display(Name = "Механік")]
        public int? MechanicId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Дата")]
        public DateTime Date { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Початок зміни")]
        public TimeSpan ShiftStart { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Кінець зміни")]
        public TimeSpan ShiftEnd { get; set; }

        [Display(Name = "Вихідний")]
        public bool IsDayOff { get; set; } = false;

        [MaxLength(200)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        public virtual Manager? Manager { get; set; }
        public virtual Mechanic? Mechanic { get; set; }

        public override string ToString()
        {
            var employee = Manager?.FullName ?? Mechanic?.FullName ?? "Невідомий";
            return $"{Date:dd.MM.yyyy}: {employee} - {ShiftStart:hh\\:mm} до {ShiftEnd:hh\\:mm}";
        }
    }
}