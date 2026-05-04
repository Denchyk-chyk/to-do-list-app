namespace Business.Models;

/// <summary>
/// Represents a business model for a task comment.
/// </summary>
public class CommentModel : Model<int>
{
    /// <summary>
    /// Gets or sets the text content of the comment.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the comment was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user who authored the comment.
    /// </summary>
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the task this comment belongs to.
    /// </summary>
    public int TaskId { get; set; }
}
