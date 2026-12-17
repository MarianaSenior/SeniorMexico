using Microsoft.EntityFrameworkCore;
using myapp.Models;

namespace myapp.Data
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        public DbSet<EmployeeTask> EmployeeTasks { get; set; }
        public DbSet<Departments> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeTask>().HasNoKey();
            modelBuilder.Entity<Departments>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }

        public List<Employee> GetEmployeesFromStoredProcedure()
        {
            return Employees.FromSqlRaw("EXEC dbo.GetEmployees").ToList();
        }

        public void ExecuteMyProcedure(int param1)
        {
            Database.ExecuteSqlRaw("EXEC dbo.MyProcedure @Param1={0}", param1);
        }
    }
}