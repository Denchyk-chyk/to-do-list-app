using Business.Interfaces;
using Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListsController(ITodoListService todoListService) : ControllerBase
{
    #region CRUD Operations

    /// <summary>
    /// Gets a specific to-do list by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoListModel>> GetById(int id)
    {
        var list = await todoListService.GetListByIdAsync(id);

        if (list is null)
        {
            return this.NotFound($"To-do list with ID {id} not found.");
        }

        return this.Ok(list);
    }

    /// <summary>
    /// Gets all to-do lists associated with a specific user.
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetByUser(string userId)
    {
        var lists = await todoListService.GetUserListsAsync(userId);
        return this.Ok(lists);
    }

    /// <summary>
    /// Creates a new to-do list for a specific owner.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create([FromBody] TodoListModel model, [FromQuery] string ownerId)
    {
        try
        {
            var createdList = await todoListService.CreateListAsync(model, ownerId);
            return this.CreatedAtAction(nameof(GetById), new { id = createdList.Id }, createdList);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates properties of an existing to-do list.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoListModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest("ID mismatch.");
        }

        try
        {
            await todoListService.UpdateListAsync(model);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a to-do list.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await todoListService.DeleteListAsync(id);
        return this.NoContent();
    }

    #endregion

    #region Access Management

    /// <summary>
    /// Shares a to-do list with another user.
    /// </summary>
    [HttpPost("{id:int}/share")]
    public async Task<IActionResult> Share(int id, [FromQuery] string targetUserId, [FromQuery] string accessLevel)
    {
        try
        {
            await todoListService.ShareListAsync(id, targetUserId, accessLevel);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Revokes a user's access to a to-do list.
    /// </summary>
    [HttpDelete("{id:int}/access/{userId}")]
    public async Task<IActionResult> RevokeAccess(int id, string userId)
    {
        await todoListService.RevokeAccessAsync(id, userId);
        return this.NoContent();
    }

    /// <summary>
    /// Gets all users who have access to a specific list.
    /// </summary>
    [HttpGet("{id:int}/accessors")]
    public async Task<ActionResult<IEnumerable<TodoListAccessModel>>> GetAccessors(int id)
    {
        var accessors = await todoListService.GetListAccessorsAsync(id);
        return this.Ok(accessors);
    }

    /// <summary>
    /// Checks if a user has sufficient permissions for a list.
    /// </summary>
    [HttpGet("{id:int}/check-access")]
    public async Task<ActionResult<bool>> CheckAccess(int id, [FromQuery] string userId, [FromQuery] string requiredLevel)
    {
        var hasAccess = await todoListService.HasAccessAsync(userId, id, requiredLevel);
        return this.Ok(hasAccess);
    }

    #endregion
}
