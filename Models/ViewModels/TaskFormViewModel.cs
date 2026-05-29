using System.ComponentModel.DataAnnotations;

namespace TaskLite.Models.ViewModels;

/// <summary>
/// ViewModel shared by Create and Edit forms.
/// Keeps form binding separate from the domain entity.
/// </summary>
public class TaskFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(120, ErrorMessage = "Title cannot exceed 120 characters.")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime? DueDate { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
}
