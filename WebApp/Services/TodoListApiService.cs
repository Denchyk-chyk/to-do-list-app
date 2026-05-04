using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides operations for managing to-do lists.
/// </summary>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
public class TodoListApiService(
    IHttpClientFactory clientFactory) :
    BaseApiService<TodoListModel>(clientFactory, ApiConstants.ListsControllerBaseUrl),
    ITodoListApiService
{
    /// <inheritdoc />
    public async Task<IEnumerable<TodoListModel>> GetByUserAsync(string userId)
    {
        var response = await this.Core.Client.GetAsync($"{this.Core.BaseAddress}/user/{userId}");
        return await ApiServiceCoreLogic<TodoListModel>.ReadCollectionAsync(response);
    }

    /// <inheritdoc />
    public async Task<ServiceOperationResult> CreateAsync(TodoListModel model, string userId)
    {
        var payload = ApiServiceCoreLogic<TodoListModel>.RemoveId(model);
        var response = await this.Core.Client.PostAsJsonAsync($"{this.Core.BaseAddress}?ownerId={userId}", payload);
        return await ApiServiceCoreLogic<ServiceOperationResult>.ToServiceResultAsync(response);
    }
}
