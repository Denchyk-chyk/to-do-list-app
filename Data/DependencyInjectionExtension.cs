using Data.Contexts;
using Data.Interfaces;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data;

/// <summary>
/// Provides extension methods for the <see cref="IServiceCollection"/> 
/// to register data layer services and database contexts.
/// </summary>
/// <remarks>
/// This class encapsulates the dependency injection logic for the Data layer, 
/// ensuring that the API or other consumer layers do not need to know 
/// the concrete implementation details of repositories.
/// </remarks>
public static class DependencyInjectionExtension
{
    /// <summary>
    /// Registers the todolists database contexts, repositories, and Unit of Work 
    /// within the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="connectionString">The connection string for the database providers.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddBaseDataLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TodoListDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ITodoListRepository, TodoListRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ITaskStatusRepository, TaskStatusRepository>();
        services.AddScoped<ITodoListAccessRepository, TodoListAccessRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<TaskDomain>();
        services.AddScoped<SocialDomain>();
        services.AddScoped<ListDomain>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
