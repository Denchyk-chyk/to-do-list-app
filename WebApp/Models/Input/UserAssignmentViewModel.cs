using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Represents the data required for the form used to assign or reassign a user to a specific task.
/// </summary>
public class UserAssignmentViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task being assigned.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the display name or title of the task.
    /// </summary>
    public string? TaskName { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user to be assigned to the task.
    /// </summary>
    [Display(Name = "Assignee")]
    public string? AssigneeName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user performing the assignment is the owner of the task.
    /// </summary>
    public bool IsOwner { get; set; }
}
