using WebApp.Models.Display;

namespace WebApp.Models.Combined;

/// <summary>
/// Represents the combined data required to display a filtered list of tasks along with the active search and filter parameters.
/// </summary>
public class TasksFilteringViewModel
{
    /// <summary>
    /// Gets or sets the set of criteria used to filter and sort the task list.
    /// </summary>
    public TaskQueryParametersViewModel? Parameters { get; set; }

    /// <summary>
    /// Gets or sets the collection of task items that match the current filtering and sorting parameters.
    /// </summary>
    public IEnumerable<TaskItemViewModel> Tasks { get; set; } = [];
}
