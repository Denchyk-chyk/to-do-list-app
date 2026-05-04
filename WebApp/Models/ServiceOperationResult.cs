namespace WebApp.Models;

/// <summary>
/// Represents the result of a service operation, including success status and an optional message.
/// </summary>
public class ServiceOperationResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the operation was successful.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Gets or sets the message associated with the operation result (e.g., error details).
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
