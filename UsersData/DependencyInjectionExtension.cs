using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace UsersData;

/// <summary>
/// Provides extension methods for registering user-related services in the dependency injection container.
/// </summary>
public static class DependencyInjectionExtension
{
    /// <summary>
    /// Registers the users database contexts
    /// within the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="connectionString">The connection string for the database providers.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddUserIdentityLayer(this IServiceCollection services, string connectionString)
    {
        _ = services.AddDbContext<UsersDbContext>(options => options.UseSqlite(connectionString));
        return services;
    }
}
