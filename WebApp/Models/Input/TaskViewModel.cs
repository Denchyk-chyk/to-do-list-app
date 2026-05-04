using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Represents the data required for the form used to create or edit a task entity.
/// </summary>
public class TaskViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the user who owns the task.
    /// </summary>
    public string? OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the parent to-do list this task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the current status of the task. Defaults to 1 (e.g., "Not Started").
    /// </summary>
    public int StatusId { get; set; } = 1;

    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the detailed description of the task requirements or content.
    /// </summary>
    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the optional deadline for the task completion.
    /// </summary>
    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user assigned to perform the task.
    /// </summary>
    public string? AssigneeId { get; set; }
}
