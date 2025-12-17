using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AutoServicePro.Core.Models;

namespace AutoServicePro.Core.Models
{
    [Table("Managers")]
    public class Manager
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ManagerId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "ПІБ")]
        public string FullName { get; set; } = "";

        [Required]
        [MaxLength(20)]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = "";

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Email (логін)")]
        public string Email { get; set; } = "";

        [Required]
        [MaxLength(255)]
        [DataType(DataType.Password)]
        [Display(Name = "Хеш пароля")]
        public string PasswordHash { get; set; } = "";

        [Required]
        [MaxLength(20)]
        [Display(Name = "Роль")]
        public string Role { get; set; } = "Manager";

        [Display(Name = "Активний")]
        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        [Display(Name = "Дата створення")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
        public virtual ICollection<Payment> ReceivedPayments { get; set; } = new List<Payment>();
        public virtual ICollection<Expense> CreatedExpenses { get; set; } = new List<Expense>();

        public override string ToString()
        {
            return $"{FullName} ({Role})";
        }
    }
}