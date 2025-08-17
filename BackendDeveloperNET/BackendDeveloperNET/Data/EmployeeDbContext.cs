using BackendDeveloperNET.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BackendDeveloperNET.Data
{
    public class EmployeeDbContext : IdentityDbContext<ApplicationUser>
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options) { }

        // DbSets para cada entidad
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<PositionHistory> PositionHistories { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }  // Tabla intermedia muchos a muchos

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Llamar al método base para que Identity funcione correctamente Manejo de Roles
            base.OnModelCreating(modelBuilder);

            // Configuración: Employee -> Department (sin cascada para evitar borrados en cascada)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
  
            // Configuración: PositionHistory -> Employee (sin cascada)
            modelBuilder.Entity<PositionHistory>()
                .HasOne(ph => ph.Employee)
                .WithMany(e => e.PositionHistories)
                .HasForeignKey(ph => ph.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración tabla intermedia EmployeeProject para relación muchos a muchos
            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}