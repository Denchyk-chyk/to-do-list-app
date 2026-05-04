using AutoMapper;
using Business.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UsersData;
using WebApp.Infrastructure;
using WebApp.Interfaces;
using WebApp.Models.Combined;
using WebApp.Models.Display;
using WebApp.Models.Input;
using WebApp.Services;

namespace WebApp.Controllers;

/// <summary>
/// Manages advanced task operations, including searching, detailed viewing, and managing task-specific metadata like comments and assignments.
/// </summary>
/// <param name="service">The service for performing task-related API operations.</param>
/// <param name="mapper">The mapper for transforming between task domain models and view models.</param>
[Authorize]
[Route("[controller]")]
public class TasksController(
    ITasksApiService taskService,
    ITagsApiService tagsService,
    ICommentsApiService commentsService,
    ITodoListApiService todoListService,
    UserManager<UserIdentityEntity> userManager,
    IMapper mapper) :
    BaseController<TaskModel, TaskViewModel, TaskItemViewModel, ITasksApiService>(mapper, taskService)
{
    #region Services

    private ITagsApiService TagsService { get; } = tagsService;

    private ITodoListApiService TodoListService { get; } = todoListService;

    private ICommentsApiService CommentsService { get; } = commentsService;

    private UserManager<UserIdentityEntity> UserManager { get; } = userManager;

    #endregion

    #region CRUD Actions

    /// <summary>
    /// Displays the detailed view of a specific to-do list, including all its tasks.
    /// </summary>
    /// <param name="listId">The identifier of the list to display.</param>
    [HttpGet("{listId:int}")]
    [HttpGet("{listId:int}/All")]
    public async Task<IActionResult> All(int listId)
    {
        var lists = await this.TodoListService.GetByUserAsync(this.UserId);
        var list = lists.FirstOrDefault(l => l.Id == listId);

        if (list is null)
        {
            return this.NotFound();
        }

        var tasks = await this.Service.GetByListAsync(listId);

        var viewModel = new ListTasksViewModel
        {
            List = this.Mapper.Map<TodoListItemViewModel>(list),
            Tasks = await this.MapTasks(tasks)
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Searches for tasks across all user lists based on a text query.
    /// </summary>
    /// <param name="query">The search string used to match task titles or descriptions.</param>
    [HttpGet("Search/{query?}")]
    public async Task<IActionResult> Search(string? query)
    {
        var tasks = await this.Service.GetByName(this.UserId, query ?? string.Empty);
        this.ViewBag.Query = query;
        return this.View(await this.MapTasks(tasks));
    }

    /// <summary>
    /// Displays the full details of a specific task, including its tags and comment history.
    /// </summary>
    /// <param name="id">The unique identifier of the task to view.</param>
    /// <param name="editCommentId">An optional identifier used to trigger the edit mode for a specific comment within the view.</param>
    /// <returns>The task details view populated with associated tags, comments, and permissions.</returns>
    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id, int? editCommentId)
    {
        var task = await this.Service.GetByIdAsync(id);
        if (task is null)
        {
            return this.NotFound();
        }

        var assignedTagsModels = await this.TagsService.GetByTask(id);
        var avaliableTags = (await this.TagsService.GetAllAsync()).Where(all => !assignedTagsModels.Any(current => current.Id == all.Id));

        var commentModels = await this.CommentsService.GetByTask(id);
        var commentViewModels = this.Mapper.Map<IEnumerable<CommentItemViewModel>>(commentModels);

        foreach (var comment in commentViewModels)
        {
            comment.IsCurrentUserAuthor = comment.AuthorId == this.UserId;
            if (comment.IsCurrentUserAuthor)
            {
                comment.AuthorName = "You";
            }
            else
            {
                comment.AuthorName = await this.GetUsername(comment.AuthorId);
            }
        }

        var viewModel = new TaskDetailsViewModel
        {
            UserId = this.UserId,
            OwnerName = await this.GetUsername(task.OwnerId),
            AssigneeName = await this.GetUsername(task.AssigneeId),
            Task = this.Mapper.Map<TaskViewModel>(task),
            CurrentTags = this.Mapper.Map<IEnumerable<TagViewModel>>(assignedTagsModels),
            AvailableTags = this.Mapper.Map<IEnumerable<TagViewModel>>(avaliableTags),
            Comments = commentViewModels,
            CurrentComment = new CommentViewModel { TaskId = id }
        };

        if (editCommentId.HasValue)
        {
            var commentToEdit = commentModels.FirstOrDefault(c => c.Id == editCommentId.Value);
            if (commentToEdit != null && commentToEdit.AuthorId == this.UserId)
            {
                viewModel.CurrentComment.Id = commentToEdit.Id;
                viewModel.CurrentComment.Text = commentToEdit.Text;
            }
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Displays the form to add a new task to a specific list.
    /// </summary>
    [HttpGet("{listId:int}/Add")]
    public IActionResult Add(int listId)
    {
        var model = new TaskViewModel { TodoListId = listId };
        return this.View(model);
    }

    /// <summary>
    /// Handles the submission of a new task.
    /// </summary>
    [HttpPost("{listId:int}/Add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int listId, TaskViewModel viewModel)
    {
        viewModel.TodoListId = listId;
        viewModel.OwnerId = this.UserId;
        return await this.HandleServiceOperation(() => this.RedirectToAll(listId), viewModel, this.Service.CreateAsync);
    }

    /// <summary>
    /// Displays the form to edit an existing task.
    /// </summary>
    /// <param name="id">The unique identifier of the task to be edited.</param>
    /// <returns>
    /// A view containing the task data mapped to an edit view model, 
    /// or <see cref="NotFoundResult"/> if the task does not exist.
    /// </returns>
    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        return await this.OpenViewWithTaskViewModel(id);
    }

    /// <summary>
    /// Handles the submission of the task edit form.
    /// </summary>
    /// <param name="viewModel">The view model containing updated task information.</param>
    /// <returns>
    /// A redirect to the list details view on success, 
    /// or the edit view with validation errors on failure.
    /// </returns>
    [ValidateAntiForgeryToken]
    [HttpPost("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id, TaskViewModel viewModel)
    {
        if (!this.ValidateId(id, viewModel))
        {
            return this.View(viewModel);
        }

        return await this.HandleServiceOperation(
            () => this.RedirectToAction(ControllersNavigator.TodoTasks.DetailsAction,
            new { viewModel.Id }), viewModel, (model) => this.Service.UpdateAsync(id, model));
    }

    /// <summary>
    /// Permanently removes a task from the system via the API.
    /// </summary>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <param name="listId">The identifier of the list to return to after deletion.</param>
    /// <returns>A redirect back to the list details view.</returns>
    [HttpPost("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int listId)
    {
        await this.Service.DeleteAsync(id);
        return this.RedirectToAll(listId);
    }

    #endregion

    #region Status Actions

    /// <summary>
    /// Updates the status of a specific task to "In Progress".
    /// </summary>
    /// <param name="id">The unique identifier of the task to start.</param>
    /// <returns>A redirect back to the task details view reflecting the status change.</returns>
    [HttpPost("Start/{id:int}")]
    public async Task<IActionResult> Start(int id)
    {
        return await this.ChangeStatus(id, ApiConstants.InProgressTaskStatus);
    }

    /// <summary>
    /// Updates the status of a specific task to "Completed".
    /// </summary>
    /// <param name="id">The unique identifier of the task to finish.</param>
    /// <returns>A redirect back to the task details view reflecting the completion.</returns>
    [HttpPost("Finish/{id:int}")]
    public async Task<IActionResult> Finish(int id)
    {
        return await this.ChangeStatus(id, ApiConstants.CompletedTaskStatus);
    }

    #endregion

    #region Assignment-Related Actions

    /// <summary>
    /// Displays the form to assign or reassign a user to a specific task.
    /// </summary>
    /// <param name="id">The unique identifier of the task to be reassigned.</param>
    /// <returns>A view containing the user assignment form.</returns>
    [HttpGet("Reassign/{id:int}")]
    public async Task<IActionResult> Reassign(int id)
    {
        var task = await this.Service.GetByIdAsync(id);

        if (task is null)
        {
            return this.NotFound();
        }

        var viewModel = new UserAssignmentViewModel
        {
            IsOwner = task.OwnerId == this.UserId,
            TaskId = task.Id,
            TaskName = task.Title,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Processes the assignment of a task to a new user.
    /// </summary>
    /// <param name="id">The identifier of the task being updated.</param>
    /// <param name="viewModel">The assignment data including the new assignee's information.</param>
    /// <returns>A redirect to the task details view on success, or the assignment view with errors on failure.</returns>
    [HttpPost("Reassign/{id:int}")]
    public async Task<IActionResult> Reassign(int id, UserAssignmentViewModel viewModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var result = await this.Service.Reassign(id, await this.GetUserId(viewModel.AssigneeName));

        if (result.IsSuccess)
        {
            if (viewModel.IsOwner)
            {
                return this.RedirectToAction(ControllersNavigator.TodoTasks.DetailsAction, new { id = viewModel.TaskId });
            }
            else
            {
                return this.RedirectToAction(ControllersNavigator.TodoTasks.AssignedAction);
            }
        }

        this.ModelState.AddModelError(string.Empty, result.Message);
        return this.View(viewModel);
    }

    /// <summary>
    /// Displays a list of all tasks currently assigned to the authenticated user.
    /// </summary>
    /// <returns>A view containing tasks where the current user is the assignee.</returns>
    [HttpGet("Assigned")]
    public async Task<IActionResult> Assigned()
    {
        return await this.Assigned(new TaskQueryParametersViewModel());
    }

    /// <summary>
    /// Displays a filtered and sorted list of tasks assigned to the current user based on provided criteria.
    /// </summary>
    /// <param name="parameters">The filtering and sorting criteria to apply to the assigned tasks.</param>
    /// <returns>A view containing the filtered collection of assigned tasks.</returns>
    [HttpPost("Assigned")]
    public async Task<IActionResult> Assigned(TaskQueryParametersViewModel parameters)
    {
        if (parameters.Tags.Count == 0)
        {
            var tags = await this.TagsService.GetAllAsync();
            parameters.Tags = this.Mapper.Map<List<TagIFilterViewModel>>(tags);
        }

        var mappedParameters = this.Mapper.Map<TaskQueryParameters>(parameters);
        var tasks = await this.Service.GetAssigned(this.UserId, mappedParameters);

        var viewModel = new TasksFilteringViewModel
        {
            Parameters = parameters,
            Tasks = await this.MapTasks(tasks)
        };

        return this.View(viewModel);
    }

    #endregion

    #region Comments Actions

    /// <summary>
    /// Processes the submission of a new comment for a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task receiving the comment.</param>
    /// <param name="text">The content of the comment extracted from the CurrentComment form field.</param>
    /// <returns>A redirect back to the task details view.</returns>
    [HttpPost("{taskId:int}/AddComment")]
    public async Task<IActionResult> AddComment(int taskId, [FromForm(Name = "CurrentComment.Text")] string text)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToTaskDetails(taskId);
        }

        var model = new CommentModel
        {
            TaskId = taskId,
            AuthorId = this.UserId,
            CreatedDate = DateTime.Now,
            Text = text,
        };

        _ = await this.CommentsService.CreateAsync(model);
        return this.RedirectToTaskDetails(taskId);
    }

    /// <summary>
    /// Processes the update of an existing comment's text.
    /// </summary>
    /// <param name="taskId">The identifier of the task the comment belongs to.</param>
    /// <param name="viewModel">The updated comment data, typically containing the ID and the new text.</param>
    /// <returns>A redirect back to the task details view on success, or the details view with errors on failure.</returns>
    [HttpPost("{taskId:int}/EditComment")]
    public async Task<IActionResult> EditComment(int taskId, [FromForm(Name = "CurrentComment")] CommentViewModel viewModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToTaskDetails(taskId);
        }

        var model = this.Mapper.Map<CommentModel>(viewModel);
        _ = await this.CommentsService.UpdateAsync(model.Id, model);
        return this.RedirectToTaskDetails(taskId);
    }

    /// <summary>
    /// Deletes a specific comment from a task.
    /// </summary>
    /// <param name="taskId">The identifier of the task the comment belongs to.</param>
    /// <param name="id">The unique identifier of the comment to be removed.</param>
    /// <returns>A redirect back to the task details view.</returns>
    [HttpPost("{taskId:int}/DeleteComment/{id:int}")]
    public async Task<IActionResult> DeleteComment(int taskId, int id)
    {
        await this.CommentsService.DeleteAsync(id);
        return this.RedirectToTaskDetails(taskId);
    }

    #endregion

    #region Supporting Methods

    private async Task<IActionResult> ChangeStatus(int id, string status)
    {
        await this.Service.ChangeStatus(id, ApiConstants.TaskStatuses[status]);
        return this.RedirectToTaskDetails(id);
    }

    private RedirectToActionResult RedirectToAll(int listId)
    {
        return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction, new { listId });
    }

    private async Task<string> GetUsername(string? userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return string.Empty;
        }

        var user = await this.UserManager.FindByIdAsync(userId);
        return user?.UserName ?? "Unknown User";
    }

    private async Task<string> GetUserId(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            return string.Empty;
        }

        var user = await this.UserManager.FindByNameAsync(userName);
        return user?.Id ?? string.Empty;
    }

    private async Task<IEnumerable<TaskItemViewModel>> MapTasks(IEnumerable<TaskModel> tasks)
    {
        var mappedTasks = this.Mapper.Map<IEnumerable<TaskItemViewModel>>(tasks);

        foreach (var task in mappedTasks)
        {
            task.UserId = this.UserId;
            task.OwnerName = await this.GetUsername(task.OwnerId);
            task.AssigneeName = await this.GetUsername(task.AssigneeId);
        }

        return mappedTasks;
    }

    #endregion
}
