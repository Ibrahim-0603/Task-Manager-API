using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Api.Models;

namespace TaskManagerApi.Api.Data;

public class AppDbContext : DbContext
{
      public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
      public DbSet<TaskItem> Tasks => Set<TaskItem>();
      public DbSet<User> Users => Set<User>();
      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
            modelBuilder.Entity<TaskItem>(entity =>
            {
                  entity.HasKey(t => t.Id);
                  entity.Property(t => t.Title).IsRequired().HasMaxLength(100);
                  entity.Property(t => t.IsCompleted).IsRequired();
                  entity.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                  entity.HasOne(t => t.User)
                  .WithMany(u => u.Tasks)
                  .HasForeignKey(t => t.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            });
      }
}