using Business.Models;
using WebApp.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines operations for managing individual tasks within to-do lists.
/// </summary>
public interface ITasksApiService : IBaseApiService<TaskModel>, ICreateApiService<TaskModel>
{
    /// <summary>
    /// Updates the status of a specific task.
    /// </summary>
    /// <param name="id">The ID of the task to update.</param>
    /// <param name="statusId">The ID of the new status.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ChangeStatus(int id, int statusId);

    /// <summary>
    /// Reassigns a task to a different user.
    /// </summary>
    /// <param name="id">The ID of the task.</param>
    /// <param name="userId">The ID of the user to whom the task is being assigned.</param>
    /// <returns>The result of the service operation.</returns>
    Task<ServiceOperationResult> Reassign(int id, string userId);

    /// <summary>
    /// Retrieves tasks assigned to a specific user based on filtering and sorting parameters.
    /// </summary>
    /// <param name="userId">The ID of the assigned user.</param>
    /// <param name="parameters">Optional filtering and sorting criteria.</param>
    /// <returns>A collection of tasks matching the criteria.</returns>
    Task<IEnumerable<TaskModel>> GetAssigned(string userId, TaskQueryParameters? parameters);

    /// <summary>
    /// Searches for tasks assigned to a user that match a specific name.
    /// </summary>
    /// <param name="userId">The ID of the assigned user.</param>
    /// <param name="name">The name or title fragment to search for.</param>
    /// <returns>A collection of tasks matching the name.</returns>
    Task<IEnumerable<TaskModel>> GetByName(string userId, string name);

    /// <summary>
    /// Retrieves all tasks associated with a specific list identifier.
    /// </summary>
    /// <param name="listId">The unique identifier of the to-do list.</param>
    /// <returns>A collection of tasks belonging to the specified list.</returns>
    Task<IEnumerable<TaskModel>> GetByListAsync(int listId);
}
