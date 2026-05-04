namespace WebApp.Models.Display;

/// <summary>
/// Represents the data required to display application error details to the user.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier for the current request, used for tracing and debugging.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Gets a value indicating whether the RequestId should be displayed in the error view.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
}
