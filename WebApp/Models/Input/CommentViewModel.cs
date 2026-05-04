using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Represents the data required for the form used to create or edit a task comment.
/// </summary>
public class CommentViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task to which this comment belongs.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the text content of the comment.
    /// </summary>
    [Required(ErrorMessage = "Comment text cannot be empty.")]
    [StringLength(1000, ErrorMessage = "Comment is too long.")]
    [Display(Name = "Your Comment")]
    public string Text { get; set; } = string.Empty;
}
