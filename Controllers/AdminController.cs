using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Helpdeskwebsite.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace Helpdeskwebsite.Controllers
{
    // Ограничиваем доступ: только для ролей Operator (Кадровик) и Admin (ИТ)
    [Authorize(Roles = "Operator,Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Вспомогательный метод для получения ID текущего авторизованного админа/оператора
        private int GetCurrentAdminId()
        {
            var claim = User.FindFirst("EmployeeId");
            return claim != null ? int.Parse(claim.Value) : 1;
        }

        // 1. Отображение главного списка сотрудников в админке
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Phones)
                .OrderBy(e => e.LastName)
                .ToListAsync();
            return View(employees);
        }

        // 2. Отображение формы добавления сотрудника
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewBag.Positions = await _context.Positions.OrderBy(p => p.Title).ToListAsync();
            return View();
        }

        // 3. Обработка формы добавления сотрудника (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee, string phoneNumbers, string phoneTypes)
        {
            ModelState.Remove("PasswordHash");
            if (ModelState.IsValid)
            {
                // Задаем стандартный временный пароль для первой авторизации нового сотрудника
                employee.PasswordHash = "mirs123";

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync(); // Сохраняем, чтобы сгенерировался EmployeeId

                // Обрабатываем переданные телефонные номера (Реализация связи 1:N)
                if (!string.IsNullOrEmpty(phoneNumbers))
                {
                    var numbers = phoneNumbers.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var types = phoneTypes.Split(',', StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < numbers.Length; i++)
                    {
                        if (i < types.Length)
                        {
                            _context.Phones.Add(new Phone
                            {
                                Number = numbers[i].Trim(),
                                PhoneType = types[i].Trim(),
                                EmployeeId = employee.Id
                            });
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                // Логируем действие в таблицу логов [2.2]
                _context.Logs.Add(new Log
                {
                    Action = "Добавление кадра",
                    Description = $"Сотрудник {employee.LastName} {employee.FirstName} успешно добавлен в базу данных.",
                    Timestamp = DateTime.Now,
                    AdminId = GetCurrentAdminId()
                });
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewBag.Positions = await _context.Positions.OrderBy(p => p.Title).ToListAsync();
            return View(employee);
        }

        // 4. Удаление сотрудника из базы данных
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            // Фиксируем имя перед удалением для корректного ведения лога
            string fullName = $"{employee.LastName} {employee.FirstName}";

            // Благодаря DeleteBehavior.Cascade, EF Core автоматически удалит все телефоны и дежурства сотрудника из СУБД
            _context.Employees.Remove(employee);

            // Логируем операцию удаления
            _context.Logs.Add(new Log
            {
                Action = "Удаление кадра",
                Description = $"Сотрудник {fullName} (ID: {id}) полностью удален из информационной системы.",
                Timestamp = DateTime.Now,
                AdminId = GetCurrentAdminId()
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 5. Вкладка 4 из Visio: Просмотр системного журнала логов (Доступна ТОЛЬКО роли Admin)
        [HttpGet]
        [Authorize(Roles = "Admin")] // Жесткое ограничение уровня ИТ-Администратора
        public async Task<IActionResult> AuditLogs()
        {
            var logs = await _context.Logs
                .Include(l => l.Admin)
                .OrderByDescending(l => l.Timestamp) // Сначала свежие логи
                .ToListAsync();
            return View(logs);
        }
    }
}

