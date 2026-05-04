using Business.Interfaces;
using Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing task comments and discussions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CommentsController(ICommentService commentService) : ControllerBase
{
    #region Retrieval Operations

    /// <summary>
    /// Retrieves a specific comment by its identifier.
    /// </summary>
    /// <param name="id">The comment identifier.</param>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommentModel>> GetById(int id)
    {
        var comment = await commentService.GetCommentByIdAsync(id);

        if (comment is null)
        {
            return this.NotFound($"Comment with ID {id} was not found.");
        }

        return this.Ok(comment);
    }

    /// <summary>
    /// Retrieves all comments associated with a specific task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    [HttpGet("task/{taskId:int}")]
    public async Task<ActionResult<IEnumerable<CommentModel>>> GetByTask(int taskId)
    {
        var comments = await commentService.GetCommentsByTaskIdAsync(taskId);
        return this.Ok(comments);
    }

    #endregion

    #region Management Operations

    /// <summary>
    /// Adds a new comment to a task.
    /// </summary>
    /// <param name="model">The comment data.</param>
    [HttpPost]
    public async Task<ActionResult<CommentModel>> Create([FromBody] CommentModel model)
    {
        try
        {
            var createdComment = await commentService.AddCommentAsync(model);

            return this.CreatedAtAction(nameof(GetById), new { id = createdComment.Id }, createdComment);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates the text content of an existing comment.
    /// </summary>
    /// <param name="id">The identifier of the comment to update.</param>
    /// <param name="text">The new content of the comment.</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] string text)
    {
        try
        {
            await commentService.UpdateCommentAsync(id, text);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a comment from the system.
    /// </summary>
    /// <param name="id">The comment identifier.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await commentService.DeleteCommentAsync(id);
        return this.NoContent();
    }

    #endregion
}
