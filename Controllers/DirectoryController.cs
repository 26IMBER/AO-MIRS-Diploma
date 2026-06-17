using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Helpdeskwebsite.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Helpdeskwebsite.Controllers
{
    public class DirectoryController : Controller
    {
        private readonly AppDbContext _context;

        // Внедрение контекста базы данных через конструктор (Реализация теории DI)
        public DirectoryController(AppDbContext context)
        {
            _context = context;
        }

        // Главный метод действия (Action), вызываемый при открытии сайта
        [HttpGet]
        public async Task<IActionResult> Index(string searchQuery, int? departmentId)
        {
            // Инициализируем модель представления
            var model = new DirectoryViewModel
            {
                SearchQuery = searchQuery,
                SelectedDepartmentId = departmentId
            };

            // 1. Выгружаем из СУБД все отделы для построения левого интерактивного меню
            model.Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();

            // 2. Выгружаем дежурных инженеров на сегодняшнюю дату (Правая панель)
            DateTime today = DateTime.Today;
            model.OnDutyEmployees = await _context.Schedules
                .Where(s => s.DutyDate.Date == today)
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Department)
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Position)
                .Select(s => s.Employee)
                .Distinct()
                .ToListAsync();

            // 3. Формируем базовый запрос на выборку сотрудников для центральной таблицы
            // Используем .Include() для жадной загрузки связанных таблиц (избегаем проблемы N+1)
            var employeesQuery = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Phones)
                .AsQueryable();

            // Если пользователь кликнул по конкретному отделу в левом меню — фильтруем по отделу
            if (departmentId.HasValue)
            {
                employeesQuery = employeesQuery.Where(e => e.DepartmentId == departmentId.Value);
            }

            // Если введен текст в поисковую строку — выполняем контекстный поиск
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                string query = searchQuery.Trim().ToLower();
                employeesQuery = employeesQuery.Where(e =>
                    e.LastName.ToLower().Contains(query) ||
                    e.FirstName.ToLower().Contains(query) ||
                    e.Position.Title.ToLower().Contains(query) ||
                    e.Department.Name.ToLower().Contains(query) ||
                    e.Phones.Any(p => p.Number.Contains(query))
                );
            }

            // Выполняем асинхронный запрос к SQL Server и записываем результаты в модель
            model.Employees = await employeesQuery
                .OrderBy(e => e.LastName)
                .ToListAsync();

            // Передаем собранную модель в Razor-представление
            return View(model);
        }
    }
}

