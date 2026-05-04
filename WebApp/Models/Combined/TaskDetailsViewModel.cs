using WebApp.Models.Display;
using WebApp.Models.Input;

namespace WebApp.Models.Combined;

/// <summary>
/// Represents the comprehensive data required to display the full details of a specific task, 
/// including associated tags, comments, and user permissions.
/// </summary>
public class TaskDetailsViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the currently authenticated user viewing the task.
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Gets or sets the core task data used for display and editing within the details view.
    /// </summary>
    public TaskViewModel Task { get; set; } = null!;

    /// <summary>
    /// Gets or sets the collection of tags currently associated with this task.
    /// </summary>
    public IEnumerable<TagViewModel> CurrentTags { get; set; } = [];

    /// <summary>
    /// Gets or sets the collection of all available tags that can be added to this task.
    /// </summary>
    public IEnumerable<TagViewModel> AvailableTags { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of comment items associated with this task for display.
    /// </summary>
    public IEnumerable<CommentItemViewModel> Comments { get; set; } = [];

    /// <summary>
    /// Gets or sets the view model used for the "Add Comment" form on the details page.
    /// </summary>
    public CommentViewModel CurrentComment { get; set; } = null!;

    /// <summary>
    /// Gets or sets the unique identifier of a tag selected from a list (e.g., for removal or addition).
    /// </summary>
    public int SelectedTagId { get; set; }

    /// <summary>
    /// Gets or sets the name of the user who created the task.
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the user assigned to the task.
    /// </summary>
    public string AssigneeName { get; set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the current user is the owner of the task.
    /// </summary>
    public bool IsOwner => this.Task.OwnerId == this.UserId;

    /// <summary>
    /// Gets a value indicating whether the task is assigned to someone other than the owner.
    /// </summary>
    public bool IsAssigned => !string.IsNullOrEmpty(this.Task.AssigneeId);
}
