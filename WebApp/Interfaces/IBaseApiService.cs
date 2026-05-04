using Business.Models;
using WebApp.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines a generic base for API interactions, handling standard CRUD operations.
/// </summary>
/// <typeparam name="TModel">The type of the data model.</typeparam>
/// <typeparam name="TKey">The type of the model's identifier.</typeparam>
public interface IBaseApiService<TModel> where TModel : Model<int>
{
    /// <summary>
    /// Sends a GET request to the API to retrieve a single resource by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the resource to retrieve.</param>
    /// <returns>The <see cref="TModel"/> if found and the request is successful; otherwise, null.</returns>
    Task<IEnumerable<TModel>> GetAllAsync();

    /// <summary>
    /// Sends a PUT request to the API to update an existing resource.
    /// </summary>
    /// <param name="id">The unique identifier of the resource to update.</param>
    /// <param name="model">The data model containing the updated information.</param>
    /// <returns>A <see cref="ServiceOperationResult"/> indicating whether the update was successful and any associated messages.</returns>
    Task<TModel?> GetByIdAsync(int id);

    /// <summary>
    /// Sends a DELETE request to the API to permanently remove a resource.
    /// </summary>
    /// <param name="id">The unique identifier of the resource to be deleted.</param>
    /// <returns>A <see cref="ServiceOperationResult"/> indicating whether the deletion was successful and any associated messages.</returns>
    Task<ServiceOperationResult> UpdateAsync(int id, TModel model);

    /// <summary>
    /// Sends a POST request to the API to create a new resource.
    /// The model is processed to exclude the unique identifier before transmission.
    /// </summary>
    /// <param name="model">The data model containing the information for the new resource.</param>
    /// <returns>A <see cref="ServiceOperationResult"/> indicating whether the creation was successful and any associated messages.</returns>
    Task DeleteAsync(int id);
}
