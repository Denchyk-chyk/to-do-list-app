using Business.Models;
using Data.Contexts;
using Data.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace WebApi.Tests.IntegrationTests;

public class TodoListsApiTests(ApiWebApplicationFactory factory) : ApiTestBase(factory)
{
    private const string DefaultOwnerId = "owner-denys";

    #region Infrastructure Helpers

    /// <summary>
    /// Resets the database and seeds a test user.
    /// </summary>
    private async Task ResetAndSeedUserAsync(string userId)
    {
        using var scope = this.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        _ = await context.Database.EnsureDeletedAsync();
        _ = await context.Database.EnsureCreatedAsync();

        _ = await context.Users.AddAsync(new UserEntity { Id = userId });
        _ = await context.SaveChangesAsync();
    }

    /// <summary>
    /// Quickly creates a list via API.
    /// </summary>
    private async Task<TodoListModel> CreateTestListAsync(string title, string ownerId)
    {
        var model = new TodoListModel { Title = title, Description = "Test Description" };
        var response = await this.Client.PostAsJsonAsync($"/api/todolists?ownerId={ownerId}", model);
        return (await response.Content.ReadFromJsonAsync<TodoListModel>())!;
    }

    #endregion

    #region CRUD Tests

    [Fact]
    public async Task CreateListReturnsCreatedAndSetsOwner()
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var model = new TodoListModel { Title = "My New List" };

        // Act
        var response = await this.Client.PostAsJsonAsync($"/api/todolists?ownerId={DefaultOwnerId}", model);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TodoListModel>();
        Assert.NotNull(created);
        Assert.Equal(model.Title, created.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateListReturnsBadRequestForInvalidTitle(string invalidTitle)
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var model = new TodoListModel { Title = invalidTitle };

        // Act
        var response = await this.Client.PostAsJsonAsync($"/api/todolists?ownerId={DefaultOwnerId}", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("To-do list title cannot be empty", content);
    }

    [Fact]
    public async Task UpdateListReturnsNoContentOnSuccess()
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var list = await this.CreateTestListAsync("Initial Title", DefaultOwnerId);
        list.Title = "Updated Title";

        // Act
        var response = await this.Client.PutAsJsonAsync($"/api/todolists/{list.Id}", list);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updated = await this.Client.GetFromJsonAsync<TodoListModel>($"/api/todolists/{list.Id}");
        Assert.Equal("Updated Title", updated?.Title);
    }

    [Fact]
    public async Task DeleteListReturnsNoContentAndRemovesData()
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var list = await this.CreateTestListAsync("To Delete", DefaultOwnerId);

        // Act
        var deleteResponse = await this.Client.DeleteAsync($"/api/todolists/{list.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await this.Client.GetAsync($"/api/todolists/{list.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    #endregion

    #region Access Control Tests

    [Fact]
    public async Task ShareValidRequestGrantsAccess()
    {
        // Arrange
        var ownerId = "owner-denys";
        var guestId = "guest-user";
        await this.ResetAndSeedUserAsync(ownerId);

        using (var scope = this.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();
            _ = db.Users.Add(new UserEntity { Id = guestId });
            _ = await db.SaveChangesAsync();
        }

        var list = await this.CreateTestListAsync("Shared List", ownerId);

        // Act
        var response = await this.Client.PostAsync($"/api/todolists/{list.Id}/share?targetUserId={guestId}&accessLevel=Viewer", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var accessors = await this.Client.GetFromJsonAsync<IEnumerable<TodoListAccessModel>>($"/api/todolists/{list.Id}/accessors");
        Assert.Contains(accessors!, a => a.UserId == guestId && a.AccessLevel == "Viewer");
    }

    [Theory]
    [InlineData("999", "Viewer", "User with ID '999' was not found")]
    [InlineData("guest-user", "SuperAdmin", "Invalid access level")]
    public async Task ShareInvalidDataReturnsBadRequest(string targetId, string level, string expectedErrorMessage)
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var list = await this.CreateTestListAsync("List", DefaultOwnerId);

        // Act
        var response = await this.Client.PostAsync($"/api/todolists/{list.Id}/share?targetUserId={targetId}&accessLevel={level}", null);
        var message = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(expectedErrorMessage, message);
    }

    [Fact]
    public async Task HasAccessWeightLogicReturnsCorrectBoolean()
    {
        // Arrange
        var ownerId = "owner-denys";
        var editorId = "editor-user";
        await this.ResetAndSeedUserAsync(ownerId);

        var list = await this.CreateTestListAsync("Weight Test", ownerId);

        using (var scope = this.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();
            _ = db.Users.Add(new UserEntity { Id = editorId });
            _ = await db.SaveChangesAsync();
        }
        _ = await this.Client.PostAsync($"/api/todolists/{list.Id}/share?targetUserId={editorId}&accessLevel=Editor", null);

        // Act & Assert
        var canView = await this.Client.GetFromJsonAsync<bool>($"/api/todolists/{list.Id}/check-access?userId={editorId}&requiredLevel=Viewer");
        var canOwn = await this.Client.GetFromJsonAsync<bool>($"/api/todolists/{list.Id}/check-access?userId={editorId}&requiredLevel=Owner");

        Assert.True(canView);
        Assert.False(canOwn);
    }

    [Fact]
    public async Task RevokeAccessOwnerRemainsInList()
    {
        // Arrange
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var list = await this.CreateTestListAsync("Indestructible Owner", DefaultOwnerId);

        // Act
        _ = await this.Client.DeleteAsync($"/api/todolists/{list.Id}/access/{DefaultOwnerId}");

        // Assert
        var accessors = await this.Client.GetFromJsonAsync<IEnumerable<TodoListAccessModel>>($"/api/todolists/{list.Id}/accessors");
        Assert.Contains(accessors!, a => a.UserId == DefaultOwnerId && a.AccessLevel == "Owner");
    }

    [Fact]
    public async Task RevokeAccessGuestIsRemovedSuccessfully()
    {
        // Arrange
        var guestId = "bye-bye-user";
        await this.ResetAndSeedUserAsync(DefaultOwnerId);
        var list = await this.CreateTestListAsync("Cleanup List", DefaultOwnerId);

        _ = await this.Client.PostAsync($"/api/todolists/{list.Id}/share?targetUserId={DefaultOwnerId}&level=Viewer", null);

        // Act
        _ = await this.Client.DeleteAsync($"/api/todolists/{list.Id}/access/{guestId}");

        // Assert
        var accessors = await this.Client.GetFromJsonAsync<IEnumerable<TodoListAccessModel>>($"/api/todolists/{list.Id}/accessors");
        Assert.DoesNotContain(accessors!, a => a.UserId == guestId);
    }

    #endregion
}
