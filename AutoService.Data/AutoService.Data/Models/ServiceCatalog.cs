using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("ServiceCatalogs")]
    public class ServiceCatalog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ServiceId { get; set; }
        
        [Required]
        [MaxLength(20)]
        [Display(Name = "Код послуги")]
        public string ServiceCode { get; set; } = "";
        
        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва послуги")]
        public string Name { get; set; } = "";
        
        [MaxLength(100)]
        [Display(Name = "Категорія")]
        public string Category { get; set; } = "Ремонт";
        
        [MaxLength(1000)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }
        
        [Range(1, 1440)]
        [Display(Name = "Тривалість (хв)")]
        public int StandardDurationMinutes { get; set; } = 60;
        
        [Range(0, double.MaxValue)]
        [Display(Name = "Базова ціна")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal BasePrice { get; set; } = 0;
        
        [Display(Name = "Активна")]
        public bool IsActive { get; set; } = true;
        
        public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
        
        public override string ToString()
        {
            return $"{ServiceCode} - {Name} ({BasePrice} грн)";
        }
    }
}