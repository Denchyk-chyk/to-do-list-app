namespace Business.Models;

/// <summary>
/// Represents a business model for a to-do list.
/// </summary>
public class TodoListModel : Model<int>
{
    /// <summary>
    /// Gets or sets the short name of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text that explains what the to-do list is for.
    /// </summary>
    public string? Description { get; set; }
}
