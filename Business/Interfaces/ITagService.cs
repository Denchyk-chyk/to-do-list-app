using Business.Models;

namespace Business.Interfaces;
/// <summary>
/// Defines the business contract for managing the global dictionary of tags.
/// </summary>
public interface ITagService
{
    #region Tag Management

    /// <summary>
    /// Retrieves a specific tag by its identifier.
    /// </summary>
    /// <param name="tagId">The unique identifier of the tag.</param>
    /// <returns>A <see cref="TagModel"/> if found; otherwise, null.</returns>
    Task<TagModel?> GetTagByIdAsync(int tagId);

    /// <summary>
    /// Retrieves all tags available in the system.
    /// </summary>
    /// <returns>A collection of all <see cref="TagModel"/> objects.</returns>
    Task<IEnumerable<TagModel>> GetAllTagsAsync();

    /// <summary>
    /// Creates a new tag in the global dictionary.
    /// </summary>
    /// <param name="model">The tag model to create.</param>
    /// <returns>The created <see cref="TagModel"/>.</returns>
    Task<TagModel> CreateTagAsync(TagModel model);

    /// <summary>
    /// Updates the properties (e.g., name) of an existing tag.
    /// </summary>
    /// <param name="model">The model containing updated tag information.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTagAsync(TagModel model);

    /// <summary>
    /// Deletes a tag from the global dictionary and removes it from all associated tasks.
    /// </summary>
    /// <param name="tagId">The unique identifier of the tag to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteTagAsync(int tagId);

    #endregion

    #region Search & Analytics

    /// <summary>
    /// Searches for tags by their name or part of it.
    /// </summary>
    /// <param name="searchTerm">The string to search for.</param>
    /// <returns>A collection of tags that match the search criteria.</returns>
    Task<IEnumerable<TagModel>> SearchTagsAsync(string searchTerm);

    #endregion
}
