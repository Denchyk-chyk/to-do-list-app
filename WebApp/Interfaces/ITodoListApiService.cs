using Business.Models;
using WebApp.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines operations for managing to-do lists.
/// </summary>
public interface ITodoListApiService : IBaseApiService<TodoListModel>
{
    /// <summary>
    /// Sends a request to the API to createa new user associated with the current user.
    /// </summary>
    /// <returns>A collection of to-do list models.</returns>
    Task<ServiceOperationResult> CreateAsync(TodoListModel model, string userId);

    /// <summary>
    /// Sends a request to the API to retrieve all to-do lists associated with the current user.
    /// </summary>
    /// <returns>A collection of to-do list models.</returns>
    Task<IEnumerable<TodoListModel>> GetByUserAsync(string userId);
}
