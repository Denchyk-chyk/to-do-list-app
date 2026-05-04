using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Represents the data required for the form used to create or edit a to-do list.
/// </summary>
public class TodoListViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the title or name of the to-do list.
    /// </summary>
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(40)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the detailed description or purpose of the to-do list.
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }
}
