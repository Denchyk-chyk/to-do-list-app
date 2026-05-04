namespace Business.Models;

/// <summary>
/// Represents a business model for an individual task.
/// </summary>
public class TaskModel : Model<int>
{
    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Gets or sets the detailed description of the task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time by which the task should be completed.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the current status.
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user assigned to the task.
    /// </summary>
    public string? AssigneeId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list this task belongs to.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user who created and owns this task.
    /// </summary>
    public string OwnerId { get; set; } = null!;
}
