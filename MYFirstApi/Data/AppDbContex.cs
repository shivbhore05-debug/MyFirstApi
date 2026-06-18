using Microsoft.EntityFrameworkCore;
using MyFirstApi.Entities;
using MYFirstApi.Entity;

namespace MyFirstApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> AccountUsers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Salary> Salaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Salary>()
                .Property(x => x.MinSalary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Salary>()
                .Property(x => x.MaxSalary)
                .HasPrecision(18, 2);
        }
    }
}