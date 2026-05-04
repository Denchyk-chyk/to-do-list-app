using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

/// <summary>
/// Represents a group of tasks with shared properties.
/// </summary>
public class TodoListEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the short name of the to-do list.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text that explains what the to-do list is for.
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the collection of tasks associated with this list.
    /// </summary>
    public virtual ICollection<TaskEntity> Tasks { get; } = [];

    /// <summary>
    /// Gets the collection of permissions various users have for this to-do list.
    /// </summary>
    public virtual ICollection<TodoListAccessEntity> Accesses { get; } = [];
}
