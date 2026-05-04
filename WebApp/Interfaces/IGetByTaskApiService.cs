using Business.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines a generic contract for retrieving entities associated with a specific task.
/// </summary>
/// <typeparam name="TModel">The type of the model, which must inherit from Model with an integer ID.</typeparam>
public interface IGetByTaskApiService<TModel> where TModel : Model<int>
{
    /// <summary>
    /// Retrieves all entities of type <typeparamref name="TModel"/> linked to a specific task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <returns>A collection of matching models.</returns>
    Task<IEnumerable<TModel>> GetByTask(int taskId);
}
