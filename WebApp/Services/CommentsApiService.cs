using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides implementation for interacting with the Comments API endpoint.
/// </summary>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
public class CommentsApiService(IHttpClientFactory clientFactory) :
    BaseApiService<CommentModel>(clientFactory, ApiConstants.CommentsControllerBaseUrl),
    ICommentsApiService
{
    private CreateApiService<CommentModel> CreateService { get; } = new(clientFactory, ApiConstants.CommentsControllerBaseUrl);

    /// <inheritdoc />
    public async Task<ServiceOperationResult> CreateAsync(CommentModel model) => await this.CreateService.CreateAsync(model);

    /// <inheritdoc />
    public override async Task<ServiceOperationResult> UpdateAsync(int id, CommentModel model)
    {
        var response = await this.Core.Client.PutAsJsonAsync($"{this.Core.BaseAddress}/{id}", model.Text);
        return await ApiServiceCoreLogic<CommentModel>.ToServiceResultAsync(response);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CommentModel>> GetByTask(int taskId)
    {
        var response = await this.Core.Client.GetAsync($"{this.Core.BaseAddress}/task/{taskId}");
        return await ApiServiceCoreLogic<CommentModel>.ReadCollectionAsync(response);
    }
}
