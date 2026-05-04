using Business.Interfaces;
using Business.Profiles;
using Business.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Business;

/// <summary>
/// Provides extension methods for registering business layer services in the DI container.
/// </summary>
public static class DependencyInjectionExtension
{
    /// <summary>
    /// Registers all business services, validators, and mapping profiles.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(typeof(AutomapperProfile));

        _ = services.AddScoped<ITaskService, TaskService>();
        _ = services.AddScoped<ITodoListService, TodoListService>();
        _ = services.AddScoped<ICommentService, CommentService>();
        _ = services.AddScoped<ITagService, TagService>();

        return services;
    }
}
