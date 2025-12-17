using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AutoServicePro.Core.Models;

namespace AutoServicePro.Core.Models
{
    [Table("OrderServices")]
    public class OrderService
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderServiceId { get; set; }
        
        [Required]
        [ForeignKey("Order")]
        [Display(Name = "Замовлення")]
        public int OrderId { get; set; }
        
        [Required]
        [ForeignKey("ServiceCatalog")]
        [Display(Name = "Послуга")]
        public int ServiceId { get; set; }
        
        [ForeignKey("Mechanic")]
        [Display(Name = "Механік")]
        public int? MechanicId { get; set; }
        
        [Range(1, 100)]
        [Display(Name = "Кількість")]
        public int Quantity { get; set; } = 1;
        
        [Range(0, double.MaxValue)]
        [Display(Name = "Ціна за шт.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }
        
        [MaxLength(50)]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Новий";
        
        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }
        
        public virtual Order Order { get; set; } = null!;
        public virtual ServiceCatalog ServiceCatalog { get; set; } = null!;
        public virtual Mechanic? Mechanic { get; set; }
        
        public override string ToString()
        {
            return $"{ServiceCatalog?.Name} x{Quantity} - {Status}";
        }
    }
}