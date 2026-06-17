using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Helpdeskwebsite.Models
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Action { get; set; } // Добавление, Удаление, Изменение

        [Required]
        public string Description { get; set; } // Подробный текст операции

        public int? AdminId { get; set; } // Может быть NULL, если запись системная
        [ForeignKey("AdminId")]
        public Employee? Admin { get; set; }
    }
}
