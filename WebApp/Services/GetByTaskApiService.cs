using Business.Models;
using WebApp.Interfaces;

namespace WebApp.Services;

/// <summary>
/// Provides a base implementation for services that retrieve entities associated with a specific task.
/// </summary>
/// <typeparam name="TModel">The type of the model, which must inherit from Model with an integer ID.</typeparam>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
/// <param name="baseAddress">The base relative URL for the specific API controller.</param>
public class GetByTaskApiService<TModel>(IHttpClientFactory clientFactory, string baseAddress) : IGetByTaskApiService<TModel> where TModel : Model<int>
{
    private ApiServiceCoreLogic<TModel> Core { get; } = new(clientFactory, baseAddress);

    /// <inheritdoc />
    public async Task<IEnumerable<TModel>> GetByTask(int taskId)
    {
        var response = await this.Core.Client.GetAsync($"{ApiConstants.TasksControllerBaseUrl}/{taskId}/tags");
        return await ApiServiceCoreLogic<TModel>.ReadCollectionAsync(response);
    }
}
