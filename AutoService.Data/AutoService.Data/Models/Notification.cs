using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NotificationId { get; set; }

        [ForeignKey("Manager")]
        [Display(Name = "Менеджер")]
        public int? ManagerId { get; set; }

        [ForeignKey("Mechanic")]
        [Display(Name = "Механік")]
        public int? MechanicId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Тип")]
        public string Type { get; set; } = "Інформація";

        [Required]
        [MaxLength(200)]
        [Display(Name = "Заголовок")]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(1000)]
        [Display(Name = "Повідомлення")]
        public string Message { get; set; } = "";

        [MaxLength(50)]
        [Display(Name = "Пов'язана сутність")]
        public string? RelatedEntityType { get; set; }

        [Display(Name = "ID сутності")]
        public int? RelatedEntityId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Створено")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Термін")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Прочитано")]
        public bool IsRead { get; set; } = false;

        public virtual Manager? Manager { get; set; }
        public virtual Mechanic? Mechanic { get; set; }

        public override string ToString()
        {
            return $"{Title} - {CreatedAt:dd.MM.yyyy HH:mm}";
        }
    }
}