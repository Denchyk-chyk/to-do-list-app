using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

/// <summary>
/// Represents an individual item within a to-do list.
/// </summary>
public class TaskEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the detailed description of the task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the date and time by which the task should be completed.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the current status.
    /// </summary>
    [Required]
    public int StatusId { get; set; }

    /// <summary>
    /// Gets or sets the status navigation property.
    /// </summary>
    [ForeignKey(nameof(StatusId))]
    public virtual TaskStatusEntity Status { get; set; } = default!;

    /// <summary>
    /// Gets or sets the identifier of the user assigned to the task.
    /// </summary>
    public string? AssigneeId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list this task belongs to.
    /// </summary>
    [Required]
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the parent to-do list.
    /// </summary>
    [ForeignKey(nameof(TodoListId))]
    public virtual TodoListEntity TodoList { get; set; } = null!;

    /// <summary>
    /// Gets or sets the collection of tags associated with this task.
    /// </summary>
    public virtual ICollection<TagEntity> Tags { get; } = [];

    /// <summary>
    /// Gets or sets the collection of comments added to this task.
    /// </summary>
    public virtual ICollection<CommentEntity> Comments { get; } = [];
}
