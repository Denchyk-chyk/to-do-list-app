namespace Business.Models;

/// <summary>
/// Represents a business model for user access permissions to a to-do list.
/// </summary>
public class TodoListAccessModel : Model<int>
{
    /// <summary>
    /// Gets or sets the foreign key to the User reference.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// Gets or sets the foreign key to the TodoList.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the access level name (e.g., "Owner", "Viewer", "Editor").
    /// </summary>
    public string AccessLevel { get; set; } = default!;
}
