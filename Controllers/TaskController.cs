using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskLite.Data;
using TaskLite.Models;
using TaskLite.Models.ViewModels;

namespace TaskLite.Controllers;

/// <summary>
/// Handles CRUD operations for tasks.
/// All actions populate ViewBag sidebar counts and use TempData for toast notifications.
/// </summary>
public class TaskController : Controller
{
    private readonly AppDbContext _context;

    public TaskController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Populates ViewBag with task counts so the sidebar badges work on every page.
    /// Called at the start of each action.
    /// </summary>
    private async System.Threading.Tasks.Task PopulateSidebarCounts()
    {
        var allTasks = await _context.Tasks.ToListAsync();
        ViewBag.TotalCount = allTasks.Count;
        ViewBag.CompletedCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Completed);
        ViewBag.PendingCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Pending);
        ViewBag.OverdueCount = allTasks.Count(t => t.DisplayStatus == TaskItemStatus.Overdue);
    }

    /// <summary>
    /// GET: /Task  or  /Task/Index?search=...&status=...
    /// Shows all tasks with optional search and status filter.
    /// </summary>
    public async Task<IActionResult> Index(string? search, string? status)
    {
        await PopulateSidebarCounts();

        var allTasks = await _context.Tasks
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var filtered = allTasks.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(t =>
                t.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<TaskItemStatus>(status, ignoreCase: true, out var statusEnum))
        {
            filtered = filtered.Where(t => t.DisplayStatus == statusEnum);
        }

        // Reuse the DashboardViewModel for the All Tasks page (same table layout).
        var viewModel = new DashboardViewModel
        {
            RecentTasks = filtered.ToList(),
            TotalCount = (int)ViewBag.TotalCount,
            CompletedCount = (int)ViewBag.CompletedCount,
            PendingCount = (int)ViewBag.PendingCount,
            OverdueCount = (int)ViewBag.OverdueCount,
            SearchTerm = search,
            StatusFilter = status
        };

        return View(viewModel);
    }

    /// <summary>
    /// GET: /Task/Create
    /// Shows an empty form for creating a new task.
    /// </summary>
    public async Task<IActionResult> Create()
    {
        await PopulateSidebarCounts();
        return View(new TaskFormViewModel());
    }

    /// <summary>
    /// POST: /Task/Create
    /// Validates and saves a new task, then redirects to the dashboard with a success message.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSidebarCounts();
            return View(vm);
        }

        var task = new TaskItem
        {
            Title = vm.Title,
            Description = vm.Description,
            DueDate = vm.DueDate,
            Status = vm.Status,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task created successfully!";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// GET: /Task/Edit/5
    /// Loads an existing task into the edit form.
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        await PopulateSidebarCounts();

        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return NotFound();

        var vm = new TaskFormViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status
        };

        return View(vm);
    }

    /// <summary>
    /// POST: /Task/Edit/5
    /// Validates and updates the task, then redirects with a success message.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaskFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSidebarCounts();
            return View(vm);
        }

        var task = await _context.Tasks.FindAsync(vm.Id);
        if (task == null)
            return NotFound();

        task.Title = vm.Title;
        task.Description = vm.Description;
        task.DueDate = vm.DueDate;
        task.Status = vm.Status;

        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task updated successfully!";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// GET: /Task/Delete/5
    /// Shows the delete confirmation page.
    /// </summary>
    public async Task<IActionResult> Delete(int id)
    {
        await PopulateSidebarCounts();

        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return NotFound();

        return View(task);
    }

    /// <summary>
    /// POST: /Task/DeleteConfirmed/5
    /// Permanently deletes the task and redirects with a success message.
    /// </summary>
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return NotFound();

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task deleted successfully!";
        return RedirectToAction("Index", "Home");
    }
}
