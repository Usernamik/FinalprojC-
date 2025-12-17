using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Номер замовлення")]
        public string OrderNumber { get; set; } = "";

        [Required]
        [ForeignKey("Client")]
        [Display(Name = "Клієнт")]
        public int ClientId { get; set; }

        [Required]
        [ForeignKey("ClientCar")]
        [Display(Name = "Автомобіль")]
        public int ClientCarId { get; set; }

        [Required]
        [ForeignKey("Manager")]
        [Display(Name = "Менеджер")]
        public int ManagerId { get; set; }

        [ForeignKey("Garage")]
        [Display(Name = "Пост ремонту")]
        public int? GarageId { get; set; }

        [ForeignKey("Mechanic")]
        [Display(Name = "Механік")]
        public int? MechanicId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Прийнято";

        [DataType(DataType.DateTime)]
        [Display(Name = "Дата створення")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Запланований початок")]
        public DateTime? PlannedStart { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Фактичний початок")]
        public DateTime? ActualStart { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Фактичне закінчення")]
        public DateTime? ActualEnd { get; set; }

        [Range(0, double.MaxValue)]
        [Display(Name = "Загальна сума")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        [Display(Name = "Оплачено")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        [Display(Name = "Знижка")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        public virtual Client Client { get; set; } = null!;
        public virtual ClientCar ClientCar { get; set; } = null!;
        public virtual Manager Manager { get; set; } = null!;
        public virtual Garage? Garage { get; set; }
        public virtual Mechanic? Mechanic { get; set; }

        public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
        public virtual ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public override string ToString()
        {
            return $"Замовлення #{OrderNumber} - {Status}";
        }
    }
}