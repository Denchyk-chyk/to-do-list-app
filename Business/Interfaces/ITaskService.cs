using Business.Models;

namespace Business.Interfaces;
/// <summary>
/// Defines the business contract for managing tasks, their statuses, and associated tags.
/// </summary>
public interface ITaskService
{
    #region Task CRUD Operations

    /// <summary>
    /// Retrieves a specific task by its unique identifier.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <returns>A <see cref="TaskModel"/> if found; otherwise, null.</returns>
    Task<TaskModel?> GetTaskByIdAsync(int taskId);

    /// <summary>
    /// Creates a new task and ensures the associated user exists in the business database.
    /// </summary>
    /// <param name="model">The task data model to create.</param>
    /// <returns>The created <see cref="TaskModel"/> with its assigned identifier.</returns>
    Task<TaskModel> CreateTaskAsync(TaskModel model);

    /// <summary>
    /// Updates the properties of an existing task.
    /// </summary>
    /// <param name="model">The task model containing updated information.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTaskAsync(TaskModel model);

    /// <summary>
    /// Removes a task from the system.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteTaskAsync(int taskId);

    #endregion

    #region Business Logic & Filtering

    /// <summary>
    /// Retrieves all tasks associated with a specific to-do list.
    /// </summary>
    /// <param name="listId">The unique identifier of the to-do list.</param>
    /// <returns>A collection of tasks belonging to the specified list.</returns>
    Task<IEnumerable<TaskModel>> GetTasksByListIdAsync(int listId);

    /// <summary>
    /// Retrieves all tasks assigned to a specific user.
    /// </summary>
    /// <param name="userId">The unique identifier of the assignee.</param>
    /// <param name="parameters">The set of filtering and sorting rules.</param>
    /// <returns>A collection of tasks assigned to the user.</returns>
    Task<IEnumerable<TaskModel>> GetAssignedTasksAsync(string userId, TaskQueryParameters? parameters);

    /// <summary>
    /// Changes the status of a specific task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="statusId">The identifier of the new status.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ChangeStatusAsync(int taskId, int statusId);

    /// <summary>
    /// Reassigns a task to a different user or unassigns it.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="newAssigneeId">The identifier of the new user, or null to unassign.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ReassignTaskAsync(int taskId, string? newAssigneeId);

    /// <summary>
    /// Retrieves a collection of tasks owned by a specific user that match a given name filter.
    /// </summary>
    /// <param name="userId">The unique identifier of the user who owns the tasks.</param>
    /// <param name="name">The string to search for within the task titles (case-insensitive partial match).</param>
    /// <returns>
    /// A task that represents the asynchronous operation. 
    /// The task result contains an <see cref="IEnumerable{TaskModel}"/> of matching tasks.
    /// </returns>
    /// <remarks>
    /// This method performs a cross-reference check against the TodoList access records 
    /// to ensure the user has the required permissions to view the tasks.
    /// </remarks>
    Task<IEnumerable<TaskModel>> GetOwnedTasksByNameAsync(string userId, string name);

    #endregion

    #region Tag Management

    /// <summary>
    /// Links a tag to a specific task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="tagId">The unique identifier of the tag.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddTagToTaskAsync(int taskId, int tagId);

    /// <summary>
    /// Unlinks a tag from a specific task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="tagId">The unique identifier of the tag.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveTagFromTaskAsync(int taskId, int tagId);

    /// <summary>
    /// Retrieves all tags associated with a specific task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <returns>A collection of tags linked to the task.</returns>
    Task<IEnumerable<TagModel>> GetTaskTagsAsync(int taskId);

    #endregion

    #region Status Metadata

    /// <summary>
    /// Retrieves all available task statuses defined in the system.
    /// </summary>
    /// <returns>A collection of all <see cref="TaskStatusModel"/> objects.</returns>
    Task<IEnumerable<TaskStatusModel>> GetAllStatusesAsync();

    #endregion
}
