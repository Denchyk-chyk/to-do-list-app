using AutoMapper;
using Business.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Interfaces;
using WebApp.Models.Combined;
using WebApp.Models.Input;

namespace WebApp.Controllers;

/// <summary>
/// Manages user interactions for creating, editing, and assigning tags to tasks.
/// </summary>
/// <param name="service">The service for performing tag-related API operations.</param>
/// <param name="mapper">The mapper for transforming between tag domain models and view models.</param>
[Authorize]
[Route("[controller]")]
public class TagsController(ITagsApiService service, IMapper mapper) :
    BaseController<TagModel, TagViewModel, TagItemViewModel, ITagsApiService>(mapper, service)
{
    #region CRUD Actions

    /// <summary>
    /// Displays a list of all tags.
    /// </summary>
    /// <returns>A view containing the collection of user-defined tags.</returns>
    [HttpGet("")]
    [HttpGet("All")]
    public async Task<IActionResult> All()
    {
        var models = await this.Service.GetAllAsync();
        return this.DisplayItems(models);
    }

    /// <summary>
    /// Displays the form for creating a new tag.
    /// </summary>
    /// <returns>The tag creation view.</returns>
    [HttpGet("Create")]
    public IActionResult Create()
    {
        return this.View();
    }

    /// <summary>
    /// Processes the submission of a new tag.
    /// </summary>
    /// <param name="viewModel">The data for the new tag.</param>
    /// <returns>A redirect to the tag list on success, or the creation view with errors on failure.</returns>
    [HttpPost("Create")]
    public async Task<IActionResult> Create(TagViewModel viewModel)
    {
        return await this.HandleServiceOperation(viewModel, this.Service.CreateAsync);
    }

    /// <summary>
    /// Displays the edit form for an existing tag.
    /// </summary>
    /// <param name="id">The unique identifier of the tag to edit.</param>
    /// <returns>The edit view populated with the tag's current data.</returns>
    [HttpGet("Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        return await this.OpenViewWithTaskViewModel(id);
    }

    /// <summary>
    /// Processes the update of an existing tag.
    /// </summary>
    /// <param name="id">The identifier of the tag being updated.</param>
    /// <param name="viewModel">The updated tag data.</param>
    /// <returns>A redirect to the tag list on success, or the edit view with errors on failure.</returns>
    [HttpPost("Edit")]
    public async Task<IActionResult> Edit(int id, TagViewModel viewModel)
    {
        if (!this.ValidateId(id, viewModel))
        {
            return this.View(viewModel);
        }

        return await this.HandleServiceOperation(viewModel, (model) => this.Service.UpdateAsync(id, model));
    }

    /// <summary>
    /// Deletes a specific tag.
    /// </summary>
    /// <param name="id">The unique identifier of the tag to be removed.</param>
    /// <returns>A redirect to the tag list after deletion.</returns>
    [HttpPost("Delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        _ = this.Service.DeleteAsync(id);
        return this.RedirectToAll();
    }

    #endregion

    #region Task-related Actions

    /// <summary>
    /// Associates an existing tag with a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task receiving the tag.</param>
    /// <param name="selectedTagId">The identifier of the tag to assign.</param>
    /// <returns>A redirect back to the task details view.</returns>
    [HttpPost("{taskId:int}/Add")]
    public async Task<IActionResult> Add(int taskId, [FromForm] int selectedTagId)
    {
        return await this.HandleChangingTags(selectedTagId, taskId, this.Service.AddAsync);
    }

    /// <summary>
    /// Removes the association between a specific tag and a task.
    /// </summary>
    /// <param name="id">The identifier of the tag to remove.</param>
    /// <param name="taskId">The identifier of the task the tag belongs to.</param>
    /// <returns>A redirect back to the task details view.</returns>
    [HttpPost("Remove/{id:int}")]
    public async Task<IActionResult> Remove(int id, [FromQuery] int taskId)
    {
        return await this.HandleChangingTags(id, taskId, this.Service.RemoveAsync);
    }

    #endregion

    #region Supporting Methods

    private async Task<IActionResult> HandleChangingTags(int id, int taskId, Func<int, int, Task> action)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToTaskDetails(taskId);
        }

        await action(taskId, id);
        return this.RedirectToTaskDetails(taskId);
    }

    #endregion
}
