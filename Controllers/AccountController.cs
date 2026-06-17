using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Helpdeskwebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdeskwebsite.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // Отображение страницы входа
        [HttpGet]
        public IActionResult Login()
        {
            // Автоматическое наполнение базы тестовыми данными (Инициализация СУБД)
            SeedData();
            return View();
        }

        // Обработка отправки формы авторизации (POST-запрос)
        [HttpPost]
        [ValidateAntiForgeryToken] // Защита от CSRF-атак
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Ищем сотрудника по Email и сразу загружаем его должность (для проверки AccessLevel)
            var employee = await _context.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Email.ToLower() == model.Email.ToLower());

            // В реальной системе здесь должна быть проверка хэша BCrypt/SHA256,
            // для диплома делаем прямое сравнение строк пароля
            if (employee == null || employee.PasswordHash != model.Password)
            {
                ModelState.AddModelError("", "Неверный Email или пароль");
                return View(model);
            }

            // Определяем текстовую роль на основе цифрового AccessLevel
            string role = "User";
            if (employee.Position.AccessLevel == 2) role = "Operator";
            if (employee.Position.AccessLevel == 3) role = "Admin";

            // СоздаемClaims (утверждения) для шифрования в Cookie-файл
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, $"{employee.LastName} {employee.FirstName}"),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, role),
                new Claim("EmployeeId", employee.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Фиксируем вход в системе авторизации .NET Core
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            // Записываем успешное событие в таблицу логов системы [2.2]
            _context.Logs.Add(new Log
            {
                Action = "Авторизация",
                Description = $"Пользователь {employee.LastName} успешно вошел в систему под ролью {role}.",
                Timestamp = DateTime.Now,
                AdminId = employee.Id
            });
            await _context.SaveChangesAsync();

            // Перенаправляем в административную панель (ее создадим на следующем шаге)
            return RedirectToAction("Index", "Admin");
        }

        // Выход из системы
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Directory");
        }

        // Страница ошибки "Доступ запрещен"
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Метод первичного наполнения СУБД (Инициализатор данных)
        private void SeedData()
        {
            if (!_context.Departments.Any())
            {
                var adminDept = new Department { Name = "ИТ-Отдел", Cabinet = "404" };
                var abonDept = new Department { Name = "Абонентский отдел", Cabinet = "101" };
                _context.Departments.AddRange(adminDept, abonDept);
                _context.SaveChanges();

                var adminPos = new Position { Title = "Системный администратор", AccessLevel = 3 };
                var operPos = new Position { Title = "Оператор справочной службы", AccessLevel = 2 };
                _context.Positions.AddRange(adminPos, operPos);
                _context.SaveChanges();

                // Создаем учетную запись главного ИТ-Администратора
                var adminUser = new Employee
                {
                    LastName = "Администратор",
                    FirstName = "Системы",
                    Email = "admin@mirs.ru",
                    PasswordHash = "admin123", // Пароль для первого входа
                    IsOnDuty = true,
                    DepartmentId = adminDept.Id,
                    PositionId = adminPos.Id
                };
                _context.Employees.Add(adminUser);
                _context.SaveChanges();
            }
        }
    }
}

