using System.ComponentModel.DataAnnotations;

namespace Helpdeskwebsite.Models
{
    public class Department
    {
        [Key] // Указывает, что это первичный ключ (PK)
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование отдела обязательно для заполнения")]
        [StringLength(150, ErrorMessage = "Название не может превышать 150 символов")]
        [Display(Name = "Подразделение")]
        public string Name { get; set; }

        [StringLength(10, ErrorMessage = "Номер кабинета слишком длинный")]
        [Display(Name = "Кабинет")]
        public string Cabinet { get; set; }

        // Навигационное свойство: у одного отдела может быть много сотрудников (1:N)
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
