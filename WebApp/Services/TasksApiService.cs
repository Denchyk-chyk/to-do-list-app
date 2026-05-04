using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides operations for managing individual tasks within to-do lists.
/// </summary>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
public class TasksApiService(IHttpClientFactory clientFactory) :
    BaseApiService<TaskModel>(clientFactory, ApiConstants.TasksControllerBaseUrl),
    ITasksApiService
{
    private CreateApiService<TaskModel> CreateService { get; } = new(clientFactory, ApiConstants.TasksControllerBaseUrl);

    /// <inheritdoc />
    public async Task<ServiceOperationResult> CreateAsync(TaskModel model) => await this.CreateService.CreateAsync(model);

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetAssigned(string userId, TaskQueryParameters? parameters)
    {
        var response = await this.Core.Client.PostAsJsonAsync($"{this.Core.BaseAddress}/assigned/{userId}", parameters);
        return await ApiServiceCoreLogic<TaskModel>.ReadCollectionAsync(response);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetByName(string userId, string name)
    {
        var response = await this.Core.Client.GetAsync($"{this.Core.BaseAddress}/{userId}/{name}");
        return await ApiServiceCoreLogic<TaskModel>.ReadCollectionAsync(response);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetByListAsync(int listId)
    {
        var response = await this.Core.Client.GetAsync($"{this.Core.BaseAddress}/list/{listId}");
        return await ApiServiceCoreLogic<TaskModel>.ReadCollectionAsync(response);
    }

    /// <inheritdoc />
    public async Task<ServiceOperationResult> Reassign(int id, string userId)
    {
        var response = await this.Core.Client.PatchAsync($"{this.Core.BaseAddress}/{id}/reassign?assigneeId={userId}", null);
        return await ApiServiceCoreLogic<TaskModel>.ToServiceResultAsync(response);
    }

    /// <inheritdoc />
    public async Task ChangeStatus(int id, int statusId)
    {
        _ = await this.Core.Client.PatchAsync($"{this.Core.BaseAddress}/{id}/status/{statusId}", null);
    }
}
