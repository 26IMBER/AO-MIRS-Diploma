using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace Helpdeskwebsite.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле Фамилия обязательно")]
        [StringLength(60)]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Поле Имя обязательно")]
        [StringLength(60)]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [StringLength(60)]
        [Display(Name = "Отчество")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Укажите корпоративный Email")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        [StringLength(100)]
        public string Email { get; set; }

        public string PasswordHash { get; set; } // Скрытое поле для хэша пароля авторизации

        [Required]
        [Display(Name = "На дежурстве")]
        public bool IsOnDuty { get; set; } // Флаг оперативного дежурства АО «МИРС»

        // Внешний ключ для связи с Отделом
        [Required]
        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // Внешний ключ для связи с Должностью
        [Required]
        public int PositionId { get; set; }
        [ForeignKey("PositionId")]
        public Position? Position { get; set; }

        // Навигационные свойства для подчиненных таблиц
        public ICollection<Phone>? Phones { get; set; } = new List<Phone>();
        public ICollection<Schedule>? Schedules { get; set; } = new List<Schedule>();
        public ICollection<Log>? Logs { get; set; } = new List<Log>();
    }
}
