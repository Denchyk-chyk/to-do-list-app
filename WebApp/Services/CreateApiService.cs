using Business.Models;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Provides a base implementation for services that support creating new model entities via the API.
/// </summary>
/// <typeparam name="TModel">The type of the model, which must inherit from Model with an integer ID.</typeparam>
/// <param name="clientFactory">The factory used to create the named HTTP client.</param>
/// <param name="baseAddress">The base relative URL for the specific API controller.</param>
public class CreateApiService<TModel>(IHttpClientFactory clientFactory, string baseAddress) : ICreateApiService<TModel> where TModel : Model<int>
{
    private ApiServiceCoreLogic<TModel> Core { get; } = new(clientFactory, baseAddress);

    /// <inheritdoc />
    public async Task<ServiceOperationResult> CreateAsync(TModel model)
    {
        var payload = ApiServiceCoreLogic<TModel>.RemoveId(model);
        var response = await this.Core.Client.PostAsJsonAsync(this.Core.BaseAddress, payload);
        return await ApiServiceCoreLogic<TModel>.ToServiceResultAsync(response);
    }
}
