using Microsoft.EntityFrameworkCore;
using TaskLite.Models;

namespace TaskLite.Data;

/// <summary>
/// Entity Framework Core database context for the TaskLite application.
/// Configured to use SQLite with enum-to-string conversion for TaskItemStatus.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>
    /// The collection of tasks stored in the database.
    /// </summary>
    public DbSet<TaskItem> Tasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            // Store the enum as a readable string ("Pending", "Completed") instead of an integer.
            entity.Property(e => e.Status)
                  .HasConversion<string>();

            // Ignore the computed DisplayStatus property — it's not a database column.
            entity.Ignore(e => e.DisplayStatus);

            entity.Property(e => e.Title).IsRequired().HasMaxLength(120);
            entity.Property(e => e.Description).HasMaxLength(500);
        });
    }
}
