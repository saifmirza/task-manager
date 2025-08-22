using Microsoft.EntityFrameworkCore;
using TaskManagementDemo.Models;

namespace TaskManagementDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TaskModel> Tasks => Set<TaskModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskModel>(entity =>
            {
                entity.Property(t => t.Title).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Description).IsRequired().HasMaxLength(500);
                entity.Property(t => t.DueDate).IsRequired();

                // Prevent duplicates (same Title on same DueDate)
                entity.HasIndex(t => new { t.Title, t.DueDate }).IsUnique();

                entity.ToTable(t =>
                    t.HasCheckConstraint("CK_Task_DueDate", "[DueDate] > GETDATE()"));
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
