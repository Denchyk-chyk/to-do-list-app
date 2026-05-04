using System.Net;
using System.Net.Http.Json;
using Business.Models;

namespace WebApi.Tests.IntegrationTests;

public class TagsApiTests(ApiWebApplicationFactory factory) : ApiTestBase(factory)
{
    #region Test Data

    /// <summary>
    /// Dictionary of invalid tag data for validation testing.
    /// </summary>
    public static TheoryData<TagModel, string> InvalidTags => new()
    {
        { new TagModel { Name = "", Color = "#FF0000" }, "Tag name cannot be empty." },
        { new TagModel { Name = "Valid Name", Color = "Red" }, "Tag color must be in a valid HEX format" },
        { new TagModel { Name = "Valid Name", Color = "#12345" }, "Tag color must be in a valid HEX format" },
        { new TagModel { Name = "Valid Name", Color = "#GG0000" }, "Tag color must be in a valid HEX format" }
    };

    #endregion

    #region Validation Tests

    [Theory]
    [MemberData(nameof(InvalidTags))]
    public async Task CreateTagReturnsBadRequestForInvalidData(TagModel model, string expectedError)
    {
        // Act
        var response = await this.Client.PostAsJsonAsync("/api/tags", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains(expectedError, content);
    }

    [Theory]
    [MemberData(nameof(InvalidTags))]
    public async Task UpdateTagReturnsBadRequestForInvalidData(TagModel model, string expectedError)
    {
        // Arrange
        var existingTag = await this.SeedSingleTagAsync("Initial", "#FFFFFF");
        model.Id = existingTag.Id;

        // Act
        var response = await this.Client.PutAsJsonAsync($"/api/tags/{model.Id}", model);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains(expectedError, content);
    }

    #endregion

    #region Lifecycle Tests (Read, Delete)

    [Fact]
    public async Task GetByIdReturnsNotFoundForInvalidId()
    {
        // Act
        var response = await this.Client.GetAsync("/api/tags/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetByIdReturnsOkForExistingTag()
    {
        // Arrange
        var tag = await this.SeedSingleTagAsync("RetrieveMe", "#112233");

        // Act
        var response = await this.Client.GetAsync($"/api/tags/{tag.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<TagModel>();
        Assert.NotNull(result);
        Assert.Equal("RetrieveMe", result.Name);
    }

    [Fact]
    public async Task DeleteTagRemovesResourceSuccessfully()
    {
        // Arrange
        var tag = await this.SeedSingleTagAsync("To Be Deleted", "#000000");

        // Act
        var deleteResponse = await this.Client.DeleteAsync($"/api/tags/{tag.Id}");
        var getResponse = await this.Client.GetAsync($"/api/tags/{tag.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    #endregion

    #region Search and Retrieval Tests

    [Theory]
    [InlineData("Work", 2)]
    [InlineData("Personal", 1)]
    [InlineData("NonExistent", 0)]
    [InlineData("", 0)]
    public async Task SearchReturnsCorrectNumberOfTags(string searchTerm, int expectedCount)
    {
        // Arrange
        await this.ResetDatabaseAsync();

        _ = await this.SeedSingleTagAsync("WorkTask", "#111111");
        _ = await this.SeedSingleTagAsync("WorkPersonal", "#222222");
        _ = await this.SeedSingleTagAsync("Home", "#333333");

        // Act
        var response = await this.Client.GetAsync($"/api/tags/search?term={searchTerm}");
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = await response.Content.ReadFromJsonAsync<IEnumerable<TagModel>>();
        Assert.NotNull(results);
        Assert.Equal(expectedCount, results.Count(t => t.Name.Contains(searchTerm) || searchTerm == ""));
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Helper to seed a single tag for specific test scenarios.
    /// </summary>
    private async Task<TagModel> SeedSingleTagAsync(string name, string color)
    {
        var model = new TagModel { Name = name, Color = color };
        var response = await this.Client.PostAsJsonAsync("/api/tags", model);
        return (await response.Content.ReadFromJsonAsync<TagModel>())!;
    }

    #endregion
}
