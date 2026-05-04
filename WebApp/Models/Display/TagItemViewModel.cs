namespace WebApp.Models.Display;

/// <summary>
/// Represents a tag entry used within a filtering interface to refine task search results.
/// </summary>
public class TagIFilterViewModel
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
    /// Gets or sets the hexadecimal or CSS color code used for the tag's visual representation.
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this tag is currently active in the filter selection.
    /// </summary>
    public bool IsSelected { get; set; }
}
