using Data.Contexts;
using Data.Entities;

namespace WebApi.Infrastructure;

/// <summary>
/// Provides methods to populate the database with initial test data.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();
        _ = await context.Database.EnsureCreatedAsync();
        await SeedAsync(context);
    }

    public static async Task SeedAsync(TodoListDbContext context)
    {
        if (context.Tasks.Any())
        {
            return;
        }

        #region Seed Users

        var user1 = new UserEntity { Id = "user-denys", };
        var user2 = new UserEntity { Id = "user-manager" };
        var user3 = new UserEntity { Id = "user-tester" };

        await context.Users.AddRangeAsync(user1, user2, user3);

        #endregion

        #region Seed Statuses

        var statusTodo = new TaskStatusEntity { Name = "To Do" };
        var statusInProgress = new TaskStatusEntity { Name = "In Progress" };
        var statusDone = new TaskStatusEntity { Name = "Done" };

        await context.TaskStatuses.AddRangeAsync(statusTodo, statusInProgress, statusDone);

        #endregion

        #region Seed Tags

        var tagBug = new TagEntity { Name = "Bug", Color = "#FF0000" };
        var tagFeature = new TagEntity { Name = "Feature", Color = "#00FF00" };
        var tagUrgent = new TagEntity { Name = "Urgent", Color = "#FFA500" };

        await context.Tags.AddRangeAsync(tagBug, tagFeature, tagUrgent);

        #endregion

        _ = await context.SaveChangesAsync();

        #region Seed TodoLists & Access

        var listWork = new TodoListEntity
        {
            Title = "Work Projects",
            Description = "Main tasks for the university project"
        };

        listWork.Accesses.Add(new TodoListAccessEntity { UserId = user1.Id, AccessLevel = "Owner" });
        listWork.Accesses.Add(new TodoListAccessEntity { UserId = user2.Id, AccessLevel = "Editor" });

        _ = await context.TodoLists.AddAsync(listWork);
        _ = await context.SaveChangesAsync();

        #endregion

        #region Seed Tasks & Comments

        var task1 = new TaskEntity
        {
            Title = "Implement DataSeeder",
            Description = "Write a class to populate SQLite with initial data",
            StatusId = statusInProgress.Id,
            TodoListId = listWork.Id,
            AssigneeId = user1.Id,
            CreatedDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(2),
        };

        task1.Tags.Add(tagFeature);
        task1.Tags.Add(tagUrgent);

        var task2 = new TaskEntity
        {
            Title = "Fix CORS Issue",
            Description = "MVC app cannot reach API due to port mismatch",
            StatusId = statusTodo.Id,
            TodoListId = listWork.Id,
            AssigneeId = user3.Id,
            CreatedDate = DateTime.UtcNow,
        };

        task2.Tags.Add(tagBug);

        await context.Tasks.AddRangeAsync(task1, task2);
        _ = await context.SaveChangesAsync();

        _ = await context.Comments.AddAsync(new CommentEntity
        {
            Text = "I'm almost done with the seeding logic!",
            AuthorId = user1.Id,
            TaskId = task1.Id,
            CreatedDate = DateTime.UtcNow
        });

        _ = await context.SaveChangesAsync();

        #endregion
    }
}
