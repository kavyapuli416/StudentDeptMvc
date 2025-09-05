using Microsoft.EntityFrameworkCore;
using StudentDeptMvc.Models;

namespace StudentDeptMvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department.Name unique (optional but nice)
            modelBuilder.Entity<Department>()
                        .HasIndex(d => d.Name)
                        .IsUnique();

            // Relationship: Department 1-* Students
            modelBuilder.Entity<Student>()
                        .HasOne(s => s.Department)
                        .WithMany(d => d.Students)
                        .HasForeignKey(s => s.DepartmentId)
                        .OnDelete(DeleteBehavior.Restrict); // prevents cascade surprises
        }
    }
}
