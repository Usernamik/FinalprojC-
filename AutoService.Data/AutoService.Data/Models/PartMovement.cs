using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("PartMovements")]
    public class PartMovement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PartMovementId { get; set; }

        [Required]
        [ForeignKey("Part")]
        [Display(Name = "Запчастина")]
        public int PartId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Тип операції")]
        public string MovementType { get; set; } = "Прихід";

        [Range(0.01, double.MaxValue)]
        [Display(Name = "Кількість")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; }

        [ForeignKey("Order")]
        [Display(Name = "Замовлення")]
        public int? OrderId { get; set; }

        [Required]
        [ForeignKey("Manager")]
        [Display(Name = "Відповідальний")]
        public int ManagerId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Дата операції")]
        public DateTime MovementDate { get; set; } = DateTime.Now;

        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        public virtual Part Part { get; set; } = null!;
        public virtual Order? Order { get; set; }
        public virtual Manager Manager { get; set; } = null!;

        public override string ToString()
        {
            return $"{MovementType}: {Part?.Name} x{Quantity}";
        }
    }
}