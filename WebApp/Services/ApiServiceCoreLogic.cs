using System.Dynamic;
using System.Reflection;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides shared core logic and HTTP client management for API service implementations.
/// </summary>
/// <typeparam name="TModel">The type of the model handled by the service.</typeparam>
public class ApiServiceCoreLogic<TModel>(IHttpClientFactory clientFactory, string baseAddress)
{
    /// <summary>
    /// Gets the base relative URL for the specific API controller.
    /// </summary>
    public string BaseAddress { get; } = baseAddress;

    /// <summary>
    /// Gets the configured HTTP client used to send requests to the API.
    /// </summary>
    public HttpClient Client { get; } = clientFactory.CreateClient(ApiConstants.ApiClientName);

    /// <summary>
    /// Deserializes a collection of models from an asynchronous HTTP response.
    /// </summary>
    /// <param name="response">The HTTP response message containing the JSON collection.</param>
    /// <returns>A collection of deserialized models.</returns>
    public static async Task<IEnumerable<TModel>> ReadCollectionAsync(HttpResponseMessage response)
    {
        return !response.IsSuccessStatusCode ?
            [] :
            await response.Content.ReadFromJsonAsync<IEnumerable<TModel>?>() ?? [];
    }

    /// <summary>
    /// Converts an HTTP response into a service-level operation result.
    /// </summary>
    /// <param name="response">The HTTP response message to evaluate.</param>
    /// <returns>A result indicating the success or failure of the service operation.</returns>
    public static async Task<ServiceOperationResult> ToServiceResultAsync(HttpResponseMessage response)
    {
        return new ServiceOperationResult
        {
            IsSuccess = response.IsSuccessStatusCode,
            Message = response.IsSuccessStatusCode ? string.Empty : await response.Content.ReadAsStringAsync()
        };
    }

    /// <summary>
    /// Creates a dynamic object containing all properties of the model except for the unique identifier.
    /// </summary>
    /// <param name="model">The model instance to process.</param>
    /// <returns>An object containing the model's data without the ID property.</returns>
    public static object RemoveId(TModel model)
    {
        var dynamicObject = new ExpandoObject() as IDictionary<string, object>;
        var properties = typeof(TModel).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in properties)
        {
            if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var value = prop.GetValue(model);
            dynamicObject.Add(prop.Name, value!);
        }

        return dynamicObject;
    }
}
