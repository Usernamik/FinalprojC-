using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Expenses")]
    public class Expense
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExpenseId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата витрати")]
        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(100)]
        [Display(Name = "Категорія")]
        public string Category { get; set; } = "Інше";

        [Range(0.01, double.MaxValue)]
        [Display(Name = "Сума")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; } = 0;

        [Required]
        [MaxLength(500)]
        [Display(Name = "Опис")]
        public string Description { get; set; } = "";

        [ForeignKey("Supplier")]
        [Display(Name = "Постачальник")]
        public int? SupplierId { get; set; }

        [MaxLength(50)]
        [Display(Name = "Номер документа")]
        public string? DocumentNumber { get; set; }

        [Required]
        [ForeignKey("Manager")]
        [Display(Name = "Створив")]
        public int CreatedByManagerId { get; set; }

        public virtual Supplier? Supplier { get; set; }
        public virtual Manager CreatedByManager { get; set; } = null!;

        public override string ToString()
        {
            return $"{Category}: {Amount} грн - {Description}";
        }
    }
}