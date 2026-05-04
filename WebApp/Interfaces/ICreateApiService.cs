using Business.Models;
using WebApp.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines a generic contract for creating new model entities via the API.
/// </summary>
/// <typeparam name="TModel">The type of the model, which must inherit from Model with an integer ID.</typeparam>
public interface ICreateApiService<TModel> where TModel : Model<int>
{
    /// <summary>
    /// Sends a POST request to the API to create a new resource.
    /// The model is processed to exclude the unique identifier before transmission.
    /// </summary>
    /// <param name="model">The data model containing the information for the new resource.</param>
    /// <returns>A <see cref="ServiceOperationResult"/> indicating whether the creation was successful and any associated messages.</returns>
    Task<ServiceOperationResult> CreateAsync(TModel model);
}
