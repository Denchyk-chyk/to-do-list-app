using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides implementation for interacting with the Tags API, supporting standard CRUD operations and task associations.
/// </summary>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
public class TagsApiService(IHttpClientFactory clientFactory) : BaseApiService<TagModel>(clientFactory, ApiConstants.TagsControllerBaseUrl), ITagsApiService
{
    private CreateApiService<TagModel> CreateService { get; } = new(clientFactory, ApiConstants.TagsControllerBaseUrl);

    private GetByTaskApiService<TagModel> GetByTaskService { get; } = new(clientFactory, ApiConstants.TagsControllerBaseUrl);

    /// <inheritdoc />
    public async Task<ServiceOperationResult> CreateAsync(TagModel model) => await this.CreateService.CreateAsync(model);

    public async Task AddAsync(int taskId, int id)
    {
        _ = await this.Core.Client.PostAsync($"{ApiConstants.TasksControllerBaseUrl}/{taskId}/tags/{id}", null);
    }

    /// <inheritdoc />
    public async Task RemoveAsync(int taskId, int id)
    {
        _ = await this.Core.Client.DeleteAsync($"{ApiConstants.TasksControllerBaseUrl}/{taskId}/tags/{id}");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TagModel>> GetByTask(int taskId) => await this.GetByTaskService.GetByTask(taskId);
}
