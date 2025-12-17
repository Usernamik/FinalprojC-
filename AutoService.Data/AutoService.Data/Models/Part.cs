using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Parts")]
    public class Part
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PartId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Артикул")]
        public string PartCode { get; set; } = "";

        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва")]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        [Display(Name = "Категорія")]
        public string Category { get; set; } = "Комплектуючі";

        [MaxLength(20)]
        [Display(Name = "Одиниця")]
        public string Unit { get; set; } = "шт.";

        [Range(0, double.MaxValue)]
        [Display(Name = "Кількість на складі")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal QuantityInStock { get; set; } = 0;

        [Range(0, double.MaxValue)]
        [Display(Name = "Мін. кількість")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MinQuantity { get; set; } = 5;

        [Range(0, double.MaxValue)]
        [Display(Name = "Ціна закупівлі")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PurchasePrice { get; set; } = 0;

        [Range(0, double.MaxValue)]
        [Display(Name = "Ціна продажу")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal RetailPrice { get; set; } = 0;

        [ForeignKey("Supplier")]
        [Display(Name = "Постачальник")]
        public int? SupplierId { get; set; }

        [MaxLength(50)]
        [Display(Name = "Місце на складі")]
        public string? Location { get; set; }

        public virtual Supplier? Supplier { get; set; }
        public virtual ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
        public virtual ICollection<PartMovement> PartMovements { get; set; } = new List<PartMovement>();

        public override string ToString()
        {
            return $"{PartCode} - {Name} ({QuantityInStock} {Unit})";
        }
    }
}