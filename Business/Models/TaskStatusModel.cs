namespace Business.Models;

/// <summary>
/// Represents a business model for a task status.
/// </summary>
public class TaskStatusModel : Model<int>
{
    /// <summary>
    /// Gets or sets the name of the status (e.g., Not Started, In Progress).
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
