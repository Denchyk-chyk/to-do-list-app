using Business.Models;
using Data.Entities;
using Data.Contexts;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace WebApi.Tests.IntegrationTests;

public class TasksApiTests(ApiWebApplicationFactory factory) : ApiTestBase(factory)
{
    private const string SecondUserId = "another-user";
    private const string DefaultUserId = "task-owner";

    #region Lifecycle Tests

    [Theory]
    [InlineData("", 1, 1, "Task title cannot be empty.")]
    [InlineData("Valid Title", 0, 1, "Task must be associated with a valid Todo List.")]
    [InlineData("Valid Title", 1, -1, "Task must have a valid status identifier.")]
    public async Task CreateTaskInvalidDataReturnsBadRequest(
        string title, int listId, int statusId, string expectedError)
    {
        // Arrange
        _ = await this.PrepareContextWithStatusesAsync();
        var model = new TaskModel
        {
            Title = title,
            TodoListId = listId,
            StatusId = statusId
        };

        // Act
        var response = await this.Client.PostAsJsonAsync("/api/tasks", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Contains(expectedError, message);
    }

    [Fact]
    public async Task CreateTaskPastDueDateReturnsBadRequest()
    {
        // Arrange
        var (listId, statusNotStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var model = new TaskModel
        {
            Title = "Back to the future",
            TodoListId = listId,
            StatusId = statusNotStartedId,
            DueDate = DateTime.UtcNow.AddDays(-5)
        };

        // Act
        var response = await this.Client.PostAsJsonAsync("/api/tasks", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Due date cannot be in the past.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TaskFullLifecycleWorksCorrectly()
    {
        // 1. Arrange & Create
        var (listId, statusNotStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var newTask = new TaskModel
        {
            Title = "Finish Integration Tests",
            TodoListId = listId,
            StatusId = statusNotStartedId
        };

        // 2. Act: POST
        var createResponse = await this.Client.PostAsJsonAsync("/api/tasks", newTask);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskModel>();
        Assert.NotNull(createdTask);

        // 3. Act: GET by ID
        var getResponse = await this.Client.GetAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // 4. Act: PUT (Update Title)
        createdTask.Title = "Updated Task Title";
        var updateResponse = await this.Client.PutAsJsonAsync($"/api/tasks/{createdTask.Id}", createdTask);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        // 5. Act: DELETE
        var deleteResponse = await this.Client.DeleteAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 6. Assert: Not Found
        var finalGetResponse = await this.Client.GetAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.NotFound, finalGetResponse.StatusCode);
    }

    #endregion

    #region Business Logic & Filtering

    [Fact]
    public async Task GetByListReturnsAllTasksForList()
    {
        // Arrange
        var (listId, notStartedId, completedId) = await this.PrepareContextWithStatusesAsync();
        await this.SeedTasksForFilteringAsync(listId, notStartedId, completedId);

        // Act
        var response = await this.Client.GetFromJsonAsync<IEnumerable<TaskModel>>($"/api/tasks/list/{listId}");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(3, response.Count());
    }

    [Fact]
    public async Task GetAssignedReturnsOnlyUserTasks()
    {
        // Arrange
        var (listId, notStartedId, completedId) = await this.PrepareContextWithStatusesAsync();
        await this.SeedTasksForFilteringAsync(listId, notStartedId, completedId);

        // Act
        var response = await this.Client.GetFromJsonAsync<IEnumerable<TaskModel>>($"/api/tasks/assigned/{DefaultUserId}");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(2, response.Count());
        Assert.All(response, t => Assert.Equal(DefaultUserId, t.AssigneeId));
    }

    [Fact]
    public async Task ReassignValidUserUpdatesSuccessfully()
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "To Reassign", notStartedId);
        var newAssignee = SecondUserId;

        // Act
        var response = await this.Client.PatchAsync($"/api/tasks/{task.Id}/reassign?assigneeId={newAssignee}", null);

        // Assert

        _ = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updated = await this.Client.GetFromJsonAsync<TaskModel>($"/api/tasks/{task.Id}");
        Assert.Equal(newAssignee, updated!.AssigneeId);
    }

    [Theory]
    [InlineData("non-existent-user", "Assignee user not found.")]
    public async Task ReassignInvalidUserReturnsBadRequest(string invalidUser, string expectedError)
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Validation Task", notStartedId);

        // Act
        var response = await this.Client.PatchAsync($"/api/tasks/{task.Id}/reassign?assigneeId={invalidUser}", null);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(expectedError, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ChangeStatusValidStatusUpdatesSuccessfully()
    {
        // Arrange
        var (listId, notStartedId, completedId) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Status Task", notStartedId);

        // Act
        var response = await this.Client.PatchAsync($"/api/tasks/{task.Id}/status/{completedId}", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updated = await this.Client.GetFromJsonAsync<TaskModel>($"/api/tasks/{task.Id}");
        Assert.Equal(completedId, updated!.StatusId);
    }

    [Fact]
    public async Task ChangeStatusInvalidStatusReturnsBadRequest()
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Status Validation", notStartedId);
        int invalidStatusId = 999;

        // Act
        var response = await this.Client.PatchAsync($"/api/tasks/{task.Id}/status/{invalidStatusId}", null);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Invalid status identifier.", await response.Content.ReadAsStringAsync());
    }

    #endregion

    #region Tag Management Tests

    [Fact]
    public async Task AddTagToTaskValidTagUpdatesTaskTagsList()
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Task with tags", notStartedId);
        var tags = await this.SeedTagsAsync();
        var targetTag = tags[0];

        // Act:
        var response = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/{targetTag.Id}", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Assert:
        var taskTags = await this.Client.GetFromJsonAsync<IEnumerable<TagModel>>($"/api/tasks/{task.Id}/tags");

        Assert.NotNull(taskTags);
        Assert.Contains(taskTags, t => t.Id == targetTag.Id);
    }

    [Fact]
    public async Task AddTagToTaskInvalidTagOrDuplicateDoesNotChangeTagsCount()
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Duplicate/Invalid Test", notStartedId);
        var tags = await this.SeedTagsAsync();
        var targetTag = tags[0];

        _ = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/{targetTag.Id}", null);

        // Act
        _ = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/{targetTag.Id}", null);
        _ = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/999", null);

        // Assert
        var taskTags = await this.Client.GetFromJsonAsync<IEnumerable<TagModel>>($"/api/tasks/{task.Id}/tags");

        _ = Assert.Single(taskTags!);
    }

    [Fact]
    public async Task RemoveTagFromTaskExistingTagRemovesOnlyTargetTag()
    {
        // Arrange
        var (listId, notStartedId, _) = await this.PrepareContextWithStatusesAsync();
        var task = await this.CreateTestTaskAsync(listId, "Cleanup Test", notStartedId);
        var tags = await this.SeedTagsAsync();

        _ = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/{tags[0].Id}", null);
        _ = await this.Client.PostAsync($"/api/tasks/{task.Id}/tags/{tags[1].Id}", null);

        // Act
        var response = await this.Client.DeleteAsync($"/api/tasks/{task.Id}/tags/{tags[0].Id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Assert
        var currentTags = await this.Client.GetFromJsonAsync<IEnumerable<TagModel>>($"/api/tasks/{task.Id}/tags");

        _ = Assert.Single(currentTags!);
        Assert.Contains(currentTags!, t => t.Id == tags[1].Id);
        Assert.DoesNotContain(currentTags!, t => t.Id == tags[0].Id);
    }

    #endregion

    #region Status Metadata Tests

    [Fact]
    public async Task GetAllStatusesReturnsAllPredefinedStatuses()
    {
        // Arrange
        _ = await this.PrepareContextWithStatusesAsync();

        // Act
        var response = await this.Client.GetFromJsonAsync<IEnumerable<TaskStatusModel>>("/api/tasks/statuses");

        // Assert
        Assert.NotNull(response);
        var statusList = response.ToList();

        Assert.Equal(3, statusList.Count);
        Assert.Contains(statusList, s => s.Name == "Not Started");
        Assert.Contains(statusList, s => s.Name == "In Progress");
        Assert.Contains(statusList, s => s.Name == "Completed");
    }

    #endregion

    #region Helpers

    private async Task<(int listId, int notStartedId, int completedId)> PrepareContextWithStatusesAsync()
    {
        await this.ResetDatabaseAsync();
        this.SetUser(DefaultUserId);

        using var scope = this.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        var statusNotStarted = new TaskStatusEntity { Name = "Not Started" };
        var statusInProgress = new TaskStatusEntity { Name = "In Progress" };
        var statusCompleted = new TaskStatusEntity { Name = "Completed" };
        db.TaskStatuses.AddRange(statusNotStarted, statusInProgress, statusCompleted);

        this.TryAddUser(db, DefaultUserId);
        this.TryAddUser(db, SecondUserId);

        var list = new TodoListEntity { Title = "Status Test List" };
        _ = db.TodoLists.Add(list);
        _ = await db.SaveChangesAsync();

        _ = db.TodoListAccesses.Add(new TodoListAccessEntity
        {
            UserId = DefaultUserId,
            TodoListId = list.Id,
            AccessLevel = "Owner"
        });

        _ = await db.SaveChangesAsync();

        return (list.Id, statusNotStarted.Id, statusCompleted.Id);
    }

    private async void TryAddUser(TodoListDbContext db, string userId)
    {
        if (await db.Users.FindAsync(userId) is null)
        {
            _ = db.Users.Add(new UserEntity { Id = userId });
        }
    }

    private async Task SeedTasksForFilteringAsync(int listId, int notStartedId, int completedId)
    {
        using var scope = this.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        var tasks = new List<TaskEntity>
        {
            new() { Title = "Task 1", TodoListId = listId, StatusId = notStartedId, AssigneeId = DefaultUserId },
            new() { Title = "Task 2", TodoListId = listId, StatusId = notStartedId, AssigneeId = SecondUserId },
            new() { Title = "Task 3", TodoListId = listId, StatusId = completedId, AssigneeId = DefaultUserId }
        };

        db.Tasks.AddRange(tasks);
        _ = await db.SaveChangesAsync();
    }

    /// <summary>
    /// Creates a task via the API for testing purposes.
    /// </summary>
    /// <param name="listId">The ID of the to-do list the task belongs to.</param>
    /// <param name="title">The title of the task.</param>
    /// <param name="statusId">The status ID of the task.</param>
    /// <param name="assigneeId">Optional user ID to whom the task is assigned.</param>
    /// <returns>A <see cref="TaskModel"/> representing the created task.</returns>
    private async Task<TaskModel> CreateTestTaskAsync(int listId, string title, int statusId, string? assigneeId = null)
    {
        var model = new TaskModel
        {
            Title = title,
            TodoListId = listId,
            StatusId = statusId,
            AssigneeId = assigneeId
        };

        var response = await this.Client.PostAsJsonAsync("/api/tasks", model);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdTask = await response.Content.ReadFromJsonAsync<TaskModel>();
        return createdTask!;
    }

    private void SetUser(string userId) => this.Client.DefaultRequestHeaders.Add("X-User-Id", userId);

    private async Task<List<TagModel>> SeedTagsAsync()
    {
        var tags = new List<TagModel>
        {
            new() { Name = "Urgent", Color = "#FF0000" },
            new() { Name = "Work", Color = "#0000FF" }
        };

        var result = new List<TagModel>();
        foreach (var tag in tags)
        {
            var response = await this.Client.PostAsJsonAsync("/api/tags", tag);
            var created = await response.Content.ReadFromJsonAsync<TagModel>();
            result.Add(created!);
        }
        return result;
    }

    #endregion
}
