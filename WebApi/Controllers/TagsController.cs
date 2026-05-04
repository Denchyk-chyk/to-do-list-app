using Business.Interfaces;
using Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing the global dictionary of tags.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TagsController(ITagService tagService) : ControllerBase
{
    #region Retrieval Operations

    /// <summary>
    /// Gets all available tags.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TagModel>>> GetAll()
    {
        var tags = await tagService.GetAllTagsAsync();
        return this.Ok(tags);
    }

    /// <summary>
    /// Gets a specific tag by its ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TagModel>> GetById(int id)
    {
        var tag = await tagService.GetTagByIdAsync(id);

        if (tag == null)
        {
            return this.NotFound($"Tag with ID {id} not found.");
        }

        return this.Ok(tag);
    }

    /// <summary>
    /// Searches for tags by name.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TagModel>>> Search([FromQuery] string? term)
    {
        var results = await tagService.SearchTagsAsync(term!);
        return this.Ok(results);
    }

    #endregion

    #region Management Operations

    /// <summary>
    /// Creates a new global tag.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TagModel>> Create([FromBody] TagModel model)
    {
        try
        {
            var createdTag = await tagService.CreateTagAsync(model);

            return this.CreatedAtAction(nameof(this.GetById), new { id = createdTag.Id }, createdTag);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates an existing tag.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] TagModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest("ID mismatch between URL and body.");
        }

        try
        {
            await tagService.UpdateTagAsync(model);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a tag from the system.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await tagService.DeleteTagAsync(id);
        return this.NoContent();
    }

    #endregion
}
