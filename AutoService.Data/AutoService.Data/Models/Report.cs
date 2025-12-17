using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServicePro.Core.Models
{
    [Table("Reports")]
    public class Report
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReportId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Тип звіту")]
        public string ReportType { get; set; } = "Фінансовий";

        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва")]
        public string Title { get; set; } = "";

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Початок періоду")]
        public DateTime PeriodStart { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Кінець періоду")]
        public DateTime PeriodEnd { get; set; }

        [Required]
        [Display(Name = "Дані звіту")]
        [Column(TypeName = "nvarchar(max)")]
        public string DataJson { get; set; } = "{}";

        [MaxLength(500)]
        [Display(Name = "Шлях до файлу")]
        public string? FilePath { get; set; }

        [Required]
        [ForeignKey("Manager")]
        [Display(Name = "Створив")]
        public int CreatedByManagerId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Створено")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Manager CreatedByManager { get; set; } = null!;

        public override string ToString()
        {
            return $"{Title} ({PeriodStart:dd.MM.yyyy} - {PeriodEnd:dd.MM.yyyy})";
        }
    }
}