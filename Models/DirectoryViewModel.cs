using System.Collections.Generic;

namespace Helpdeskwebsite.Models
{
    public class DirectoryViewModel
    {
        // Строка, которую пользователь ввел в поиск
        public string SearchQuery { get; set; }

        // Идентификатор выбранного отдела (для фильтрации по дереву подразделений)
        public int? SelectedDepartmentId { get; set; }

        // Список всех отделов для вывода в левое меню
        public List<Department> Departments { get; set; } = new List<Department>();

        // Список сотрудников, попавших под условия поиска или фильтрации
        public List<Employee> Employees { get; set; } = new List<Employee>();

        // Список инженеров, дежурящих на текущую дату
        public List<Employee> OnDutyEmployees { get; set; } = new List<Employee>();
    }
}
