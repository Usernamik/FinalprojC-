using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("ClientCars")]
    public class ClientCar
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientCarId { get; set; }
        
        [Required]
        [ForeignKey("Client")]
        [Display(Name = "Клієнт")]
        public int ClientId { get; set; }
        
        [Required]
        [MaxLength(50)]
        [Display(Name = "Марка")]
        public string Brand { get; set; } = "";
        
        [Required]
        [MaxLength(50)]
        [Display(Name = "Модель")]
        public string Model { get; set; } = "";
        
        [Range(1900, 2100)]
        [Display(Name = "Рік випуску")]
        public int Year { get; set; } = DateTime.Now.Year;
        
        [Required]
        [MaxLength(20)]
        [Display(Name = "Державний номер")]
        public string LicensePlate { get; set; } = "";
        
        [MaxLength(17)]
        [Display(Name = "VIN код")]
        public string? VIN { get; set; }
        
        [MaxLength(30)]
        [Display(Name = "Колір")]
        public string? Color { get; set; }
        
        [Range(0, double.MaxValue)]
        [Display(Name = "Пробіг (км)")]
        [Column(TypeName = "decimal(10,1)")]
        public decimal? Mileage { get; set; }
        
        [DataType(DataType.Date)]
        [Display(Name = "Наступна ТО")]
        public DateTime? NextMaintenanceDate { get; set; }
        
        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }
        
        public virtual Client Client { get; set; } = null!;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        
        public override string ToString()
        {
            return $"{Brand} {Model} ({LicensePlate})";
        }

        [NotMapped]
        public string CarDisplay => $"{Brand} {Model} ({LicensePlate})";
    }
}