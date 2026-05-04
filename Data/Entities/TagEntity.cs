using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

/// <summary>
/// Represents a label that can be associated with multiple tasks.
/// </summary>
public class TagEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the color of the tag.
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the collection of tasks associated with this tag.
    /// </summary>
    public virtual ICollection<TaskEntity> Tasks { get; } = [];
}
