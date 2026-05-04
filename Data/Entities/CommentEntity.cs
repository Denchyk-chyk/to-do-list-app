using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

/// <summary>
/// Represents a comment added to a specific task.
/// </summary>
public class CommentEntity : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the text content of the comment.
    /// </summary>
    [Required]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the comment was created.
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the unique identifier of the user who authored the comment.
    /// </summary>
    [Required]
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the task this comment belongs to.
    /// </summary>
    [Required]
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the parent task.
    /// </summary>
    [ForeignKey(nameof(TaskId))]
    public virtual TaskEntity Task { get; set; } = null!;
}
