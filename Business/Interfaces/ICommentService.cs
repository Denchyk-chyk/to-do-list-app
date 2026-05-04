using Business.Models;

namespace Business.Interfaces;
/// <summary>
/// Defines the business contract for managing comments within tasks.
/// </summary>
public interface ICommentService
{
    #region Comment Lifecycle

    /// <summary>
    /// Adds a new comment to a task and records the timestamp.
    /// </summary>
    /// <param name="model">The comment model containing text and association data.</param>
    /// <returns>The created <see cref="CommentModel"/> with assigned identifier and date.</returns>
    Task<CommentModel> AddCommentAsync(CommentModel model);

    /// <summary>
    /// Updates the text of an existing comment. 
    /// Typically restricted to the original author.
    /// </summary>
    /// <param name="commentId">The unique identifier of the comment.</param>
    /// <param name="newText">The updated content of the comment.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateCommentAsync(int commentId, string newText);

    /// <summary>
    /// Permanently removes a comment from the system.
    /// </summary>
    /// <param name="commentId">The unique identifier of the comment to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteCommentAsync(int commentId);

    #endregion

    #region Retrieval & Filtering

    /// <summary>
    /// Retrieves all comments associated with a specific task, ordered by date.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <returns>A collection of comments for the specified task.</returns>
    Task<IEnumerable<CommentModel>> GetCommentsByTaskIdAsync(int taskId);

    /// <summary>
    /// Retrieves a specific comment by its identifier.
    /// </summary>
    /// <param name="commentId">The unique identifier of the comment.</param>
    /// <returns>A <see cref="CommentModel"/> if found; otherwise, null.</returns>
    Task<CommentModel?> GetCommentByIdAsync(int commentId);

    #endregion
}
