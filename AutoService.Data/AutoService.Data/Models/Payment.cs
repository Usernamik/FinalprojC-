using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Payments")]
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("Order")]
        [Display(Name = "Замовлення")]
        public int OrderId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Дата платежу")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Range(0.01, double.MaxValue)]
        [Display(Name = "Сума")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; } = 0;

        [Required]
        [MaxLength(30)]
        [Display(Name = "Спосіб оплати")]
        public string PaymentMethod { get; set; } = "Готівка";

        [MaxLength(50)]
        [Display(Name = "Номер транзакції")]
        public string? TransactionNumber { get; set; }

        [Required]
        [ForeignKey("Manager")]
        [Display(Name = "Отримав")]
        public int ReceivedByManagerId { get; set; }

        [MaxLength(500)]
        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        public virtual Order Order { get; set; } = null!;
        public virtual Manager ReceivedByManager { get; set; } = null!;

        public override string ToString()
        {
            return $"Платіж {Amount} грн ({PaymentMethod})";
        }
    }
}