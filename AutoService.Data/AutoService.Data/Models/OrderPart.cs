using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("OrderParts")]
    public class OrderPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderPartId { get; set; }
        
        [Required]
        [ForeignKey("Order")]
        [Display(Name = "Замовлення")]
        public int OrderId { get; set; }
        
        [Required]
        [ForeignKey("Part")]
        [Display(Name = "Запчастина")]
        public int PartId { get; set; }
        
        [Range(0.01, double.MaxValue)]
        [Display(Name = "Кількість")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; } = 1;
        
        [Range(0, double.MaxValue)]
        [Display(Name = "Ціна за шт.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }
        
        public virtual Order Order { get; set; } = null!;
        public virtual Part Part { get; set; } = null!;
        
        public override string ToString()
        {
            return $"{Part?.Name} x{Quantity}";
        }
    }
}