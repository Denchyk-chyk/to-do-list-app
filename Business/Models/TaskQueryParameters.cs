namespace Business.Models;

/// <summary>
/// Represents filtering and sorting criteria for task queries.
/// </summary>
public class TaskQueryParameters
{
    /// <summary>
    /// Gets or sets the list of status IDs to filter by.
    /// </summary>
    public ICollection<int> Statuses { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of tag IDs to filter by.
    /// </summary>
    public ICollection<int> TagIds { get; set; } = [];

    /// <summary>
    /// Gets or sets the field used to sort the results.
    /// </summary>
    public TaskSortFields SortBy { get; set; } = TaskSortFields.None;

    /// <summary>
    /// Gets or sets a value indicating whether the results should be sorted in descending order.
    /// </summary>
    public bool IsDescending { get; set; }
}

/// <summary>
/// Specifies the available fields for sorting tasks.
/// </summary>
public enum TaskSortFields
{
    /// <summary>
    /// No sorting applied.
    /// </summary>
    None,

    /// <summary>
    /// Sort by the task title.
    /// </summary>
    Name,

    /// <summary>
    /// Sort by the task owner's identifier.
    /// </summary>
    Owner,

    /// <summary>
    /// Sort by the task description.
    /// </summary>
    Description,

    /// <summary>
    /// Sort by the date the task was created.
    /// </summary>
    CreatedDate,

    /// <summary>
    /// Sort by the task's due date.
    /// </summary>
    DueDate,
}
