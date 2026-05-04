using System.Security.Claims;
using AutoMapper;
using Business.Models;
using Microsoft.AspNetCore.Mvc;
using WebApp.Infrastructure;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Controllers;

/// <summary>
/// Provides a generic base for controllers that handle CRUD operations and view mapping, 
/// reducing boilerplate for standard entity management.
/// </summary>
/// <typeparam name="TModel">The business or domain model type.</typeparam>
/// <typeparam name="TViewModel">The view model type used for forms (Create/Edit).</typeparam>
/// <typeparam name="TItemViewModel">The view model type used for list displays.</typeparam>
/// <typeparam name="TService">The service type responsible for business logic.</typeparam>
public class BaseController<TModel, TViewModel, TItemViewModel, TService>(IMapper mapper, TService service) : Controller
    where TModel : Model<int>
    where TViewModel : ViewModel
    where TItemViewModel : class
    where TService : IBaseApiService<TModel>
{
    #region Properties

    /// <summary>
    /// Gets or sets the mapper used to transform between domain models and view models.
    /// </summary>
    protected IMapper Mapper { get; set; } = mapper;

    /// <summary>
    /// Gets the service instance used to execute business operations.
    /// </summary>
    protected TService Service { get; } = service;

    /// <summary>
    /// Gets the unique identifier of the currently authenticated user from the claims principal.
    /// </summary>
    protected string UserId => this.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    #endregion

    #region Views Display

    /// <summary>
    /// Maps a collection of domain models to list-item view models and renders them.
    /// </summary>
    /// <param name="models">The collection of business models to display.</param>
    /// <returns>A view containing the list of items.</returns>
    protected IActionResult DisplayItems(IEnumerable<TModel> models)
    {
        var viewModels = this.Mapper.Map<IEnumerable<TItemViewModel>>(models);
        return this.View(viewModels);
    }

    /// <summary>
    /// Retrieves a model by its identifier, maps it to a view model, and opens the corresponding view.
    /// </summary>
    /// <param name="id">The unique identifier of the entity.</param>
    /// <returns>The view populated with the entity's data.</returns>
    protected async Task<IActionResult> OpenViewWithTaskViewModel(int id)
    {
        var model = await this.Service.GetByIdAsync(id);

        if (model is null)
        {
            return this.NotFound();
        }

        var viewModel = this.Mapper.Map<TViewModel>(model);
        return this.View(viewModel);
    }

    #endregion

    #region Operations Handling

    /// <summary>
    /// Executes a service operation by mapping a view model to a domain model and handling the result.
    /// </summary>
    /// <param name="viewModel">The data transfer object from the view.</param>
    /// <param name="operation">The service delegate to execute.</param>
    /// <returns>A redirect to the 'All' action on success, or the current view with errors on failure.</returns>
    protected async Task<IActionResult> HandleServiceOperation(TViewModel viewModel, Func<TModel, Task<ServiceOperationResult>> operation)
    {
        return await this.HandleServiceOperation(this.RedirectToAll, viewModel, operation);
    }

    /// <summary>
    /// Executes a service operation by mapping a view model to a domain model and handling the result.
    /// </summary>
    /// <param name="redirect">A delegate that returns the <see cref="IActionResult"/> to execute upon a successful operation.</param>
    /// <param name="viewModel">The data transfer object from the view.</param>
    /// <param name="operation">The service delegate to execute.</param>
    /// <returns>The result of the redirect delegate on success, or the current view with errors on failure.</returns>
    protected async Task<IActionResult> HandleServiceOperation(Func<IActionResult> redirect, TViewModel viewModel, Func<TModel, Task<ServiceOperationResult>> operation)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var model = this.Mapper.Map<TModel>(viewModel);
        var result = await operation(model);

        if (result.IsSuccess)
        {
            return redirect();
        }

        this.ModelState.AddModelError(string.Empty, result.Message);
        return this.View(viewModel);
    }

    #endregion

    #region Redirecting

    /// <summary>
    /// Redirects the current request to the 'All' action of the current controller, 
    /// typically used after a successful data modification.
    /// </summary>
    /// <returns>A redirect result to the list view of the entity.</returns>
    protected virtual IActionResult RedirectToAll()
    {
        return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction);
    }

    /// <summary>
    /// Redirects the current request to the 'Details' action of the Tasks controller, 
    /// typically used after a successful data modification.
    /// </summary>
    /// <param name="taskId"></param>
    /// <returns>A redirect result to the list view of the entity.</returns>
    protected RedirectToActionResult RedirectToTaskDetails(int taskId)
    {
        return this.RedirectToAction(ControllersNavigator.TodoTasks.DetailsAction, ControllersNavigator.TodoTasks.Controller, new { id = taskId });
    }

    #endregion

    #region Validation

    /// <summary>
    /// Validates that the identifier provided in the URL matches the identifier within the view model 
    /// to ensure data integrity during updates.
    /// </summary>
    /// <param name="id">The identifier from the route.</param>
    /// <param name="viewModel">The view model containing the submitted data.</param>
    /// <returns>True if the identifiers match; otherwise, false.</returns>
    protected virtual bool ValidateId(int id, TViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            this.ModelState.AddModelError(string.Empty, "Id mismatch.");
            return false;
        }

        return true;
    }

    #endregion
}
