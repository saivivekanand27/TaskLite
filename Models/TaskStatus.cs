namespace TaskLite.Models;

/// <summary>
/// Represents the current status of a task.
/// Overdue is calculated at runtime, not stored in DB — 
/// but we include it here so views can display it.
/// </summary>
public enum TaskItemStatus
{
    Pending = 0,
    Completed = 1,
    Overdue = 2
}
