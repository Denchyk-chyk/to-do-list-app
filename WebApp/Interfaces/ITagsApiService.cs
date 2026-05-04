using Business.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines methods to interact with the Tags API for CRUD operations.
/// </summary>
public interface ITagsApiService : IBaseApiService<TagModel>, ICreateApiService<TagModel>, IGetByTaskApiService<TagModel>
{
    /// <summary>
    /// Associates an existing tag with a specific task.
    /// </summary>
    /// <param name="taskId">The ID of the task.</param>
    /// <param name="id">The ID of the tag to add.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddAsync(int taskId, int id);

    /// <summary>
    /// Removes the association between a specific tag and a task.
    /// </summary>
    /// <param name="taskId">The ID of the task.</param>
    /// <param name="id">The ID of the tag to remove.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveAsync(int taskId, int id);
}
