using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Mechanics")]
    public class Mechanic
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MechanicId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "ПІБ")]
        public string FullName { get; set; } = "";

        [Required]
        [MaxLength(20)]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = "";

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Спеціалізація")]
        public string Specialization { get; set; } = "Загальний ремонт";

        [MaxLength(50)]
        [Display(Name = "Кваліфікація")]
        public string Qualification { get; set; } = "3 розряд";

        [Range(0, double.MaxValue)]
        [Display(Name = "Погодинна ставка")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal HourlyRate { get; set; } = 150;

        [Display(Name = "Активний")]
        public bool IsActive { get; set; } = true;

        [DataType(DataType.Date)]
        [Display(Name = "Дата прийому")]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        [InverseProperty("Mechanic")]
        public virtual ICollection<Order> AssignedOrders { get; set; } = new List<Order>();

        [InverseProperty("Mechanic")]
        public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();

        [InverseProperty("Mechanic")]
        public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();

        [InverseProperty("Mechanic")]
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public override string ToString()
        {
            return $"{FullName} ({Specialization})";
        }
    }
}