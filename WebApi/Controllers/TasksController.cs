using Business.Interfaces;
using Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    #region CRUD Operations

    /// <summary>
    /// Retrieves a specific task by its identifier.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskModel>> GetById(int id)
    {
        var task = await taskService.GetTaskByIdAsync(id);

        if (task is null)
        {
            return this.NotFound($"Task with ID {id} was not found.");
        }

        return this.Ok(task);
    }

    /// <summary>
    /// Creates a new task within a to-do list.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskModel>> Create([FromBody] TaskModel model)
    {
        try
        {
            var createdTask = await taskService.CreateTaskAsync(model);
            return this.CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates an existing task's properties.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest("ID mismatch.");
        }

        try
        {
            await taskService.UpdateTaskAsync(model);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a task from the system.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await taskService.DeleteTaskAsync(id);
        return this.NoContent();
    }

    #endregion

    #region Filtering & Assignment

    /// <summary>
    /// Retrieves all tasks belonging to a specific to-do list.
    /// </summary>
    [HttpGet("list/{listId:int}")]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetByList(int listId)
    {
        var tasks = await taskService.GetTasksByListIdAsync(listId);
        return this.Ok(tasks);
    }

    /// <summary>
    /// Retrieves all tasks assigned to a specific user.
    /// </summary>
    [HttpPost("assigned/{userId}")]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetAssigned(string userId, TaskQueryParameters? parameters)
    {
        var tasks = await taskService.GetAssignedTasksAsync(userId, parameters);
        return this.Ok(tasks);
    }

    /// <summary>
    /// Reassigns a task to another user.
    /// </summary>
    [HttpPatch("{id:int}/reassign")]
    public async Task<IActionResult> Reassign(int id, [FromQuery] string? assigneeId)
    {
        try
        {
            await taskService.ReassignTaskAsync(id, assigneeId);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Changes the status of a specific task.
    /// </summary>
    [HttpPatch("{id:int}/status/{statusId:int}")]
    public async Task<IActionResult> ChangeStatus(int id, int statusId)
    {
        try
        {
            await taskService.ChangeStatusAsync(id, statusId);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Searches for tasks by title for a specific user.
    /// </summary>
    /// <param name="userId">The ID of the user owning the tasks.</param>
    /// <param name="name">The search string to match against task titles.</param>
    /// <returns>A list of tasks containing the search string in their title.</returns>
    [HttpGet("{userId}/{name}")]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetByName(string userId, string name)
    {
        var tasks = await taskService.GetOwnedTasksByNameAsync(userId, name);
        return this.Ok(tasks);
    }

    #endregion

    #region Tag Management

    /// <summary>
    /// Assigns a tag to a task.
    /// </summary>
    [HttpPost("{id:int}/tags/{tagId:int}")]
    public async Task<IActionResult> AddTag(int id, int tagId)
    {
        await taskService.AddTagToTaskAsync(id, tagId);
        return this.NoContent();
    }

    /// <summary>
    /// Removes a tag from a task.
    /// </summary>
    [HttpDelete("{id:int}/tags/{tagId:int}")]
    public async Task<IActionResult> RemoveTag(int id, int tagId)
    {
        await taskService.RemoveTagFromTaskAsync(id, tagId);
        return this.NoContent();
    }

    /// <summary>
    /// Gets all tags associated with a specific task.
    /// </summary>
    [HttpGet("{id:int}/tags")]
    public async Task<ActionResult<IEnumerable<TagModel>>> GetTags(int id)
    {
        var tags = await taskService.GetTaskTagsAsync(id);
        return this.Ok(tags);
    }

    #endregion

    #region Metadata

    /// <summary>
    /// Retrieves all possible task statuses.
    /// </summary>
    [HttpGet("statuses")]
    public async Task<ActionResult<IEnumerable<TaskStatusModel>>> GetStatuses()
    {
        var statuses = await taskService.GetAllStatusesAsync();
        return this.Ok(statuses);
    }

    #endregion
}
