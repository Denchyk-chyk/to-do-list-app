using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

/// <summary>
/// Defines the access level (Owner, Viewer, Editor) for a user on a specific to-do list.
/// </summary>
public class TodoListAccessEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the foreign key to the User reference.
    /// </summary>
    [Required]
    public string UserId { get; set; } = default!;

    /// <summary>
    /// Gets or sets the foreign key to the TodoList.
    /// </summary>
    [Required]
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the access level name (e.g., "Owner", "Viewer", "Editor").
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string AccessLevel { get; set; } = default!;

    /// <summary>
    /// Gets or sets the navigation property for the user.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual UserEntity User { get; set; } = default!;

    /// <summary>
    /// Gets or sets the navigation property for the to-do list.
    /// </summary>
    [ForeignKey(nameof(TodoListId))]
    public virtual TodoListEntity TodoList { get; set; } = default!;
}
