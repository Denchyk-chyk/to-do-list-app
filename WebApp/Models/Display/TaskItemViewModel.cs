namespace WebApp.Models.Display;

/// <summary>
/// Represents a task entry intended for display within a list, providing a summary of task status and associated metadata.
/// </summary>
public class TaskItemViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the currently authenticated user viewing the task.
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Gets or sets the unique identifier of the user who owns the task.
    /// </summary>
    public string OwnerId { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the user who created the task.
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique identifier of the user assigned to the task.
    /// </summary>
    public string AssigneeId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the user assigned to the task.
    /// </summary>
    public string AssigneeName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the title or headline of the task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a brief summary or content of the task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task has been marked as finished.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task's deadline has passed without completion.
    /// </summary>
    public bool IsOverdue { get; set; }

    /// <summary>
    /// Gets or sets the formatted string representation of the task's deadline.
    /// </summary>
    public string? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list this task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets a value indicating whether the current user is the owner of the task.
    /// </summary>
    public bool IsOwner => this.OwnerId == this.UserId;
}
