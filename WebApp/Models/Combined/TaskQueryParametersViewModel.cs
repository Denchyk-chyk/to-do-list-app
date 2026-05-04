using WebApp.Models.Display;
using WebApp.Services;

namespace WebApp.Models.Combined;

/// <summary>
/// Represents the parameters used to filter and sort tasks within the user interface.
/// </summary>
public class TaskQueryParametersViewModel
{
    /// <summary>
    /// Gets the list of display names for fields that tasks can be sorted by.
    /// </summary>
    public static string[] TaskSortFieldNames { get; } =
    [
        "None",
        "Name",
        "Owner",
        "Description",
        "Created Date",
        "Due Date"
    ];

    /// <summary>
    /// Gets the set of all possible task status values as defined by the API constants.
    /// </summary>
    public static List<string> AllStatuses { get; } =
    [
        ApiConstants.NotStartedTaskStatus,
        ApiConstants.InProgressTaskStatus,
        ApiConstants.CompletedTaskStatus
    ];

    /// <summary>
    /// Gets or sets the collection of statuses currently selected for filtering.
    /// </summary>
    public List<string> Statuses { get; set; } = [];

    /// <summary>
    /// Gets or sets the collection of tags used as filter criteria.
    /// </summary>
    public List<TagIFilterViewModel> Tags { get; set; } = [];

    /// <summary>
    /// Gets or sets the index of the field used for sorting, corresponding to <see cref="TaskSortFieldNames"/>.
    /// </summary>
    public int SortBy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the sort order should be descending.
    /// </summary>
    public bool IsDescending { get; set; }
}
