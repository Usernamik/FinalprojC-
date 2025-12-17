using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Clients")]
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "ПІБ")]
        public string FullName { get; set; } = "";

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

        [DataType(DataType.Date)]
        [Display(Name = "Дата реєстрації")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        [Range(0, 100)]
        [Display(Name = "Знижка %")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercent { get; set; } = 0;

        public virtual ICollection<ClientCar> ClientCars { get; set; } = new List<ClientCar>();
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        public override string ToString()
        {
            return $"{FullName} ({Phone})";
        }
    }
}