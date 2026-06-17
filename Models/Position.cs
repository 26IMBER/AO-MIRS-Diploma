using System.ComponentModel.DataAnnotations;

namespace Helpdeskwebsite.Models
{
    public class Position
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название должности обязательно")]
        [StringLength(100)]
        [Display(Name = "Должность")]
        public string Title { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Уровень доступа должен быть от 1 до 3")]
        [Display(Name = "Уровень прав")]
        public int AccessLevel { get; set; } // 1 - Чтение, 2 - Оператор, 3 - ИТ-Админ

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
