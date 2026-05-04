using Data.Contexts;
using Microsoft.Extensions.DependencyInjection;

namespace WebApi.Tests.IntegrationTests;

public abstract class ApiTestBase(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    protected HttpClient Client { get; } = factory.CreateClient();
    protected ApiWebApplicationFactory Factory { get; } = factory;

    protected async Task ResetDatabaseAsync()
    {
        using var scope = this.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        _ = await context.Database.EnsureDeletedAsync();
        _ = await context.Database.EnsureCreatedAsync();
    }
}
