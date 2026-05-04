namespace WebApp.Services;

/// <summary>
/// Provides a least of constant values commonly used across the app.
/// </summary>
public static class ApiConstants
{
    /// <summary>The access level string for list owners.</summary>
    public const string OwnerAccessLevel = "Owner";

    /// <summary>The base URL path for the tags API endpoint.</summary>
    public const string TagsControllerBaseUrl = "api/tags";

    /// <summary>The base URL path for the tasks API endpoint.</summary>
    public const string TasksControllerBaseUrl = "api/tasks";

    /// <summary>The base URL path for the to-do lists API endpoint.</summary>
    public const string ListsControllerBaseUrl = "api/todolists";

    /// <summary>The base URL path for the comments API endpoint.</summary>
    public const string CommentsControllerBaseUrl = "api/comments";

    /// <summary>The name assigned to the HTTP client for the To-do API.</summary>
    public const string ApiClientName = "TodoApi";

    /// <summary>The display name for tasks that have not started.</summary>
    public const string NotStartedTaskStatus = "Not Started";

    /// <summary>The display name for tasks currently in progress.</summary>
    public const string InProgressTaskStatus = "In Progress";

    /// <summary>The display name for finished tasks.</summary>
    public const string CompletedTaskStatus = "Completed";

    /// <summary>
    /// Maps task status names to their corresponding database identifiers.
    /// </summary>
    public static Dictionary<string, int> TaskStatuses { get; } = new Dictionary<string, int>
    {
        [NotStartedTaskStatus] = 1,
        [InProgressTaskStatus] = 2,
        [CompletedTaskStatus] = 3,
    };
}
