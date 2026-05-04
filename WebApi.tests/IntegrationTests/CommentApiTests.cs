using Business.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace WebApi.Tests.IntegrationTests;

public class CommentsApiTests(ApiWebApplicationFactory factory) : ApiTestBase(factory)
{
    private const string AuthorId = "comment-author";

    #region Lifecycle Tests

    [Theory]
    [InlineData("", 1, AuthorId, "Comment text cannot be empty.")]
    [InlineData("Valid text", 0, AuthorId, "Comment must be associated with a valid Task.")]
    [InlineData("Valid text", 1, "", "Comment must have an author.")]
    public async Task CreateInvalidDataReturnsBadRequest(string text, int taskId, string authorId, string expectedError)
    {
        // Arrange
        _ = await this.PrepareTaskContextAsync();
        var model = new CommentModel { Text = text, TaskId = taskId, AuthorId = authorId };

        // Act
        var response = await this.Client.PostAsJsonAsync("/api/comments", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(expectedError, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CommentFullLifecycleAndFilteringByTask()
    {
        // 1. Arrange
        var taskId = await this.PrepareTaskContextAsync();
        var commentModel = new CommentModel
        {
            Text = "Initial comment",
            TaskId = taskId,
            AuthorId = AuthorId
        };

        // 2. Act: Create
        var createResponse = await this.Client.PostAsJsonAsync("/api/comments", commentModel);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<CommentModel>();

        // 3. Act: Update
        var updatedText = "Updated comment text";
        var updateResponse = await this.Client.PutAsJsonAsync($"/api/comments/{created!.Id}", updatedText);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        // 4. Act: GetByTask
        _ = await this.Client.PostAsJsonAsync("/api/comments", new CommentModel
        {
            Text = "Second comment",
            TaskId = taskId,
            AuthorId = AuthorId
        });

        var taskComments = await this.Client.GetFromJsonAsync<IEnumerable<CommentModel>>($"/api/comments/task/{taskId}");

        // Assert Filtering
        Assert.Equal(2, taskComments!.Count());
        Assert.Contains(taskComments!, c => c.Text == updatedText);

        // 5. Act: Delete
        var deleteResponse = await this.Client.DeleteAsync($"/api/comments/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 6. Assert: GetById -> NotFound
        var getResponse = await this.Client.GetAsync($"/api/comments/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    #endregion

    #region HelperMethods

    private async Task<int> PrepareTaskContextAsync()
    {
        await this.ResetDatabaseAsync();

        using var scope = this.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Data.Contexts.TodoListDbContext>();

        _ = db.Users.Add(new Data.Entities.UserEntity { Id = AuthorId });

        var status = new Data.Entities.TaskStatusEntity { Name = "In Progress" };
        var list = new Data.Entities.TodoListEntity { Title = "Task List" };
        _ = db.TaskStatuses.Add(status);
        _ = db.TodoLists.Add(list);
        _ = await db.SaveChangesAsync();

        var task = new Data.Entities.TaskEntity
        {
            Title = "Target Task",
            TodoListId = list.Id,
            StatusId = status.Id
        };
        _ = db.Tasks.Add(task);
        _ = await db.SaveChangesAsync();

        return task.Id;
    }

    #endregion
}