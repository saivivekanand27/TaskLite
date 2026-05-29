using Microsoft.EntityFrameworkCore;
using TaskLite.Models;

namespace TaskLite.Data;

/// <summary>
/// Seeds the database with sample tasks if it's empty.
/// Called once during application startup in Development mode.
/// </summary>
public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure the database and all tables exist.
        context.Database.EnsureCreated();

        // Only seed if the Tasks table is empty.
        if (context.Tasks.Any())
            return;

        var now = DateTime.UtcNow;

        context.Tasks.AddRange(
            new TaskItem
            {
                Title = "Design landing page",
                Description = "Wireframes and mockups for new homepage",
                Status = TaskItemStatus.Completed,
                DueDate = now.AddDays(-21).Date,
                CreatedAt = now.AddDays(-28)
            },
            new TaskItem
            {
                Title = "Write API documentation",
                Description = "Document all REST endpoints with examples",
                Status = TaskItemStatus.Pending,
                DueDate = now.AddDays(7).Date,
                CreatedAt = now.AddDays(-5)
            },
            new TaskItem
            {
                Title = "Fix login session bug",
                Description = "Sessions expire too quickly on mobile devices",
                Status = TaskItemStatus.Pending, // Will appear as Overdue because DueDate is in the past
                DueDate = now.AddDays(-14).Date,
                CreatedAt = now.AddDays(-20)
            },
            new TaskItem
            {
                Title = "Set up CI/CD pipeline",
                Description = "GitHub Actions workflow for automatic deployment",
                Status = TaskItemStatus.Pending,
                DueDate = now.AddDays(14).Date,
                CreatedAt = now.AddDays(-3)
            },
            new TaskItem
            {
                Title = "User research interviews",
                Description = "Schedule 5 user interviews about onboarding",
                Status = TaskItemStatus.Pending, // Will appear as Overdue because DueDate is in the past
                DueDate = now.AddDays(-21).Date,
                CreatedAt = now.AddDays(-30)
            },
            new TaskItem
            {
                Title = "Database schema review",
                Description = "Review all table indexes and constraints",
                Status = TaskItemStatus.Completed,
                DueDate = now.AddDays(-30).Date,
                CreatedAt = now.AddDays(-35)
            },
            new TaskItem
            {
                Title = "Mobile responsive testing",
                Description = "Test all pages on iPhone and Android",
                Status = TaskItemStatus.Pending,
                DueDate = now.AddDays(30).Date,
                CreatedAt = now.AddDays(-2)
            },
            new TaskItem
            {
                Title = "Performance audit",
                Description = "Run Lighthouse audit and fix critical issues",
                Status = TaskItemStatus.Completed,
                DueDate = now.AddDays(-14).Date,
                CreatedAt = now.AddDays(-21)
            }
        );

        context.SaveChanges();
    }
}
