namespace Business.Models;

/// <summary>
/// Represents a business model for a task label.
/// </summary>
public class TagModel : Model<int>
{
    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the color of the tag.
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Gets or set's the number of tasks the tag is assigned to.
    /// </summary>
    public int IsAssigned { get; set; }
}
