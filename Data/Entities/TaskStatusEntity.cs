using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

/// <summary>
/// Represents the possible state of a task.
/// </summary>
public class TaskStatusEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the name of the status (e.g., Not Started, In Progress).
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets the collection of tasks that currently have this status.
    /// </summary>
    public virtual ICollection<TaskEntity> Tasks { get; } = [];
}
