using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Represents the data required for the form used to create or update a tag.
/// </summary>
public class TagViewModel : ViewModel
{
    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    [Required]
    [StringLength(40)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hexadecimal color code for the tag, including the '#' symbol.
    /// </summary>
    [Required]
    [Length(7, 7)]
    public string Color { get; set; } = "FDFDFD";
}
