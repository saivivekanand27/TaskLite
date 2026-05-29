using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskLite.Data;
using TaskLite.Models;
using TaskLite.Models.ViewModels;

namespace TaskLite.Controllers;

/// <summary>
/// Handles the Dashboard page — the main landing page of the application.
/// Displays KPI cards, search/filter controls, and the recent tasks table.
/// </summary>
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET: / or /Home/Index
    /// Loads all tasks, calculates overdue status, applies filters, and returns the dashboard.
    /// </summary>
    public async Task<IActionResult> Index(string? search, string? status)
    {
        // Load all tasks from the database, newest first.
        var allTasks = await _context.Tasks
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        // --- Calculate aggregate counts using the computed DisplayStatus ---
        int totalCount = allTasks.Count;
        int completedCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Completed);
        int overdueCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Overdue);
        int pendingCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Pending);

        // Store counts in ViewBag so the sidebar can show badges.
        ViewBag.TotalCount = totalCount;
        ViewBag.CompletedCount = completedCount;
        ViewBag.PendingCount = pendingCount;
        ViewBag.OverdueCount = overdueCount;

        // --- Apply filters to the task list ---
        var filtered = allTasks.AsEnumerable();

        // Search filter: match title (case-insensitive).
        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(t =>
                t.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        // Status filter: match against the computed DisplayStatus.
        if (!string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<TaskItemStatus>(status, ignoreCase: true, out var statusEnum))
        {
            filtered = filtered.Where(t => t.DisplayStatus == statusEnum);
        }

        var viewModel = new DashboardViewModel
        {
            RecentTasks = filtered.ToList(),
            TotalCount = totalCount,
            CompletedCount = completedCount,
            PendingCount = pendingCount,
            OverdueCount = overdueCount,
            SearchTerm = search,
            StatusFilter = status
        };

        return View(viewModel);
    }
}
