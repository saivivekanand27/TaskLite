namespace TaskLite.Models.ViewModels;

/// <summary>
/// ViewModel for the Dashboard (Home/Index).
/// Contains filtered task list, aggregate counts, and active filter state.
/// </summary>
public class DashboardViewModel
{
    public List<TaskItem> RecentTasks { get; set; } = new();
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public int PendingCount { get; set; }
    public int OverdueCount { get; set; }
    public string? SearchTerm { get; set; }
    public string? StatusFilter { get; set; }

    /// <summary>
    /// Completion rate as an integer percentage (0–100).
    /// </summary>
    public int CompletedPercent =>
        TotalCount > 0 ? (int)Math.Round((double)CompletedCount / TotalCount * 100) : 0;
}
