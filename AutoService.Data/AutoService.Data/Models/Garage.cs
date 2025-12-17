using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AutoServicePro.Core.Models;

namespace AutoServicePro.Core.Models
{
    [Table("Garages")]
    public class Garage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GarageId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Назва")]
        public string Name { get; set; } = "Пост 1";

        [MaxLength(200)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [MaxLength(500)]
        [Display(Name = "Обладнання")]
        public string? Equipment { get; set; }

        [Display(Name = "Доступний")]
        public bool IsAvailable { get; set; } = true;

        [Range(1, 10)]
        [Display(Name = "Макс. авто/день")]
        public int MaxCarsPerDay { get; set; } = 3;

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        public override string ToString()
        {
            return $"{Name} ({(IsAvailable ? "Вільний" : "Зайнятий")})";
        }
    }
}