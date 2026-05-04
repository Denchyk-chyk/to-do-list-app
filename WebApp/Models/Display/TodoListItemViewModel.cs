namespace WebApp.Models.Display;

/// <summary>
/// Represents a to-do list entry intended for display within a collection or overview list.
/// </summary>
public class TodoListItemViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the title or name of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a brief summary or description of the to-do list's purpose.
    /// </summary>
    public string? Description { get; set; }
}
