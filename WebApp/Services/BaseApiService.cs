using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides a generic base for API interactions, handling standard CRUD operations.
/// </summary>
/// <typeparam name="TModel">The type of the data model.</typeparam>
public abstract class BaseApiService<TModel>(IHttpClientFactory clientFactory, string baseAddress) : IBaseApiService<TModel> where TModel : Model<int>
{
    /// <summary>
    /// Gets the core logic handler containing the HTTP client and shared API utilities.
    /// </summary>
    protected ApiServiceCoreLogic<TModel> Core { get; } = new(clientFactory, baseAddress);

    /// <inheritdoc />
    public async Task<IEnumerable<TModel>> GetAllAsync()
    {
        var response = await this.Core.Client.GetAsync(this.Core.BaseAddress);
        return await ApiServiceCoreLogic<TModel>.ReadCollectionAsync(response);
    }

    /// <inheritdoc />
    public async Task<TModel?> GetByIdAsync(int id)
    {
        var response = await this.Core.Client.GetAsync($"{this.Core.BaseAddress}/{id}");

        return !response.IsSuccessStatusCode ?
            null :
            await response.Content.ReadFromJsonAsync<TModel?>();
    }

    /// <inheritdoc />
    public virtual async Task<ServiceOperationResult> UpdateAsync(int id, TModel model)
    {
        var response = await this.Core.Client.PutAsJsonAsync($"{this.Core.BaseAddress}/{id}", model);
        return await ApiServiceCoreLogic<TModel>.ToServiceResultAsync(response);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        _ = await this.Core.Client.DeleteAsync($"{this.Core.BaseAddress}/{id}");
    }
}
