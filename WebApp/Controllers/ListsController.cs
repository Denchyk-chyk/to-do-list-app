using AutoMapper;
using Business.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Infrastructure;
using WebApp.Interfaces;
using WebApp.Models.Display;
using WebApp.Models.Input;

namespace WebApp.Controllers;

/// <summary>
/// Controller for handling user interactions with to-do lists.
/// </summary>
[Authorize]
[Route("/")]
[Route("[controller]")]
public class ListsController(ITodoListApiService todoListService, IMapper mapper) :
    BaseController<TodoListModel, TodoListViewModel, TodoListItemViewModel, ITodoListApiService>(mapper, todoListService)
{
    /// <summary>
    /// Displays a list of all to-do lists created by the current user.
    /// </summary>
    /// <returns>A view containing the collection of user-defined tags.</returns>
    [HttpGet("/")]
    [HttpGet("All")]
    public async Task<IActionResult?> All()
    {
        var models = await this.Service.GetByUserAsync(this.UserId);
        return this.DisplayItems(models);
    }

    /// <summary>
    /// Action method that provides the view for creating a new to-do list.
    /// </summary>
    /// <returns>The create list view.</returns>
    [HttpGet("Create")]
    public IActionResult Create()
    {
        return this.View();
    }

    /// <summary>
    /// Action method that handles the submission of the new to-do list.
    /// </summary>
    /// <param name="viewModel">The data submitted from the creation form.</param>
    /// <returns>A redirect to the list index if successful, or the form view with errors if not.</returns>
    [HttpPost("Create")]
    public async Task<IActionResult> Create(TodoListViewModel viewModel)
    {
        return await this.HandleServiceOperation(viewModel, (model) => this.Service.CreateAsync(model, this.UserId));
    }

    /// <summary>
    /// Action method to display the edit page for a specific to-do list.
    /// </summary>
    /// <param name="id">The identifier of the list to edit.</param>
    [HttpGet("{id:int}/Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var models = await this.Service.GetByUserAsync(this.UserId);
        var model = models.FirstOrDefault(l => l.Id == id);

        if (model is null)
        {
            return this.NotFound();
        }

        var viewModel = this.Mapper.Map<TodoListViewModel>(model);
        return this.View(viewModel);
    }

    /// <summary>
    /// Action method to handle the submission of the edited to-do list.
    /// </summary>
    [HttpPost("{id:int}/Edit")]
    public async Task<IActionResult> Edit(int id, TodoListViewModel viewModel)
    {
        if (!this.ValidateId(id, viewModel))
        {
            return this.View(viewModel);
        }

        return await this.HandleServiceOperation(viewModel, (model) => this.Service.UpdateAsync(id, model));
    }

    /// <summary>
    /// Action method to delete a specific to-do list.
    /// </summary>
    /// <param name="id">he identifier of the list to delete.</param>
    /// <returns></returns>
    [HttpPost("{id:int}/Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.Service.DeleteAsync(id);
        return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction, ControllersNavigator.TodoLists.Controller);
    }
}
