using Microsoft.EntityFrameworkCore;

namespace Helpdeskwebsite.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Регистрируем наши модели в виде коллекций DbSet (это будущие таблицы СУБД)
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Log> Logs { get; set; }

        // Настройка правил ссылочной целостности при сборке моделей
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настраиваем каскадное удаление телефонов при удалении сотрудника
            modelBuilder.Entity<Phone>()
                .HasOne(p => p.Employee)
                .WithMany(e => e.Phones)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настраиваем каскадное удаление графиков при удалении сотрудника
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.Schedules)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настраиваем безопасное поведение для логов: при увольнении админа лог остается (AdminId = NULL)
            modelBuilder.Entity<Log>()
                .HasOne(l => l.Admin)
                .WithMany(e => e.Logs)
                .HasForeignKey(l => l.AdminId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
