namespace WebApp.Models.Combined;

/// <summary>
/// Represents a tag entry intended for display within a list, including its association status with a task.
/// </summary>
public class TagItemViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the tag.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the tag.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hexadecimal or CSS color code associated with the tag.
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this tag is currently assigned to the task being viewed.
    /// </summary>
    public bool IsAssigned { get; set; }
}
