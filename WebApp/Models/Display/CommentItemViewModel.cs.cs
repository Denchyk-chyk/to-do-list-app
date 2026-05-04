namespace WebApp.Models.Display;

/// <summary>
/// Represents a single comment entry intended for display within a list of task comments.
/// </summary>
public class CommentItemViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the content of the comment.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the comment was posted.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user who authored the comment.
    /// </summary>
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the user who authored the comment.
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the currently authenticated user is the author of this comment.
    /// </summary>
    public bool IsCurrentUserAuthor { get; set; }
}
