using System.ComponentModel.DataAnnotations;

namespace TaskLite.Models;

/// <summary>
/// Core domain model representing a single task in the system.
/// Maps directly to the Tasks table in SQLite.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(120, ErrorMessage = "Title cannot exceed 120 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Computed property — a task is overdue if it's pending and past its due date.
    /// This is NOT stored in the database.
    /// </summary>
    public TaskItemStatus DisplayStatus
    {
        get
        {
            if (Status == TaskItemStatus.Pending
                && DueDate.HasValue
                && DueDate.Value.Date < DateTime.Today)
            {
                return TaskItemStatus.Overdue;
            }
            return Status;
        }
    }
}
