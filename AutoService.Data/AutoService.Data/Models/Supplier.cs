using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierId { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва компанії")]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        [Display(Name = "Контактна особа")]
        public string? ContactPerson { get; set; }

        [Required]
        [MaxLength(20)]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = "";

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [MaxLength(200)]
        [Display(Name = "Адреса")]
        public string? Address { get; set; }

        [MaxLength(100)]
        [Display(Name = "Умови оплати")]
        public string? PaymentTerms { get; set; }

        public virtual ICollection<Part> Parts { get; set; } = new List<Part>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

        public override string ToString()
        {
            return Name;
        }
    }
}