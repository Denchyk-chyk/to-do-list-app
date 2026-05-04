using System.Linq.Expressions;
using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Business.Services;

/// <summary>
/// Implements business logic for managing tasks, statuses, and tags.
/// </summary>
public class TaskService(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseService(unitOfWork, mapper), ITaskService
{
    #region Task CRUD Operations

    /// <inheritdoc />
    public async Task<TaskModel?> GetTaskByIdAsync(int taskId)
    {
        var entity = await this.UnitOfWork.TaskRepository.GetByIdAsync(taskId);
        return this.Mapper.Map<TaskModel?>(entity);
    }

    /// <inheritdoc />
    public async Task<TaskModel> CreateTaskAsync(TaskModel model)
    {
        ValidateTask(model);

        if (!string.IsNullOrEmpty(model.AssigneeId))
        {
            await this.EnsureUserExistsAsync(model.AssigneeId);
        }

        var entity = this.Mapper.Map<TaskEntity>(model);
        entity.CreatedDate = DateTime.UtcNow;

        await this.UnitOfWork.TaskRepository.AddAsync(entity);
        await this.UnitOfWork.SaveAsync();

        return this.Mapper.Map<TaskModel>(entity);
    }

    /// <inheritdoc />
    public async Task UpdateTaskAsync(TaskModel model)
    {
        ValidateTask(model);

        if (!string.IsNullOrEmpty(model.AssigneeId))
        {
            await this.EnsureUserExistsAsync(model.AssigneeId);
        }

        var entity = this.Mapper.Map<TaskEntity>(model);
        this.UnitOfWork.TaskRepository.Update(entity);
        await this.UnitOfWork.SaveAsync();
    }

    /// <inheritdoc />
    public async Task DeleteTaskAsync(int taskId)
    {
        var entity = await this.UnitOfWork.TaskRepository.GetByIdAsync(taskId);
        if (entity is not null)
        {
            this.UnitOfWork.TaskRepository.Delete(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    #endregion

    #region Business Logic & Filtering

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetTasksByListIdAsync(int listId)
    {
        var entities = await this.UnitOfWork.TaskRepository.FindAsync(t => t.TodoListId == listId);
        return this.Mapper.Map<IEnumerable<TaskModel>>(entities);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetOwnedTasksByNameAsync(string userId, string name)
    {
        var accessRecords = await this.UnitOfWork.TodoListAccessRepository
            .FindAsync(a => a.UserId == userId);

        var listIds = accessRecords.Select(a => a.TodoListId).ToList();

        var entities = await this.UnitOfWork.TaskRepository.FindAsync(t =>
            listIds.Contains(t.TodoListId) &&
            EF.Functions.Like(t.Title, $"%{name}%"));

        return this.Mapper.Map<IEnumerable<TaskModel>>(entities);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskModel>> GetAssignedTasksAsync(string userId, TaskQueryParameters? parameters)
    {
        Expression<Func<TaskEntity, bool>> predicate = t => t.AssigneeId == userId;

        if (parameters != null)
        {
            if (parameters.Statuses?.Count > 0)
            {
                // Copy to local variable for the closure
                var selectedStatuses = parameters.Statuses.ToList();
                predicate = Combine(predicate, t => selectedStatuses.Contains(t.Status.Id));
            }

            if (parameters.TagIds?.Count > 0)
            {
                foreach (var tagId in parameters.TagIds)
                {
                    var currentId = tagId;
                    predicate = Combine(predicate, t => t.Tags.Any(tag => tag.Id == currentId));
                }
            }
        }

        var entities = await this.UnitOfWork.TaskRepository.FindAsync(predicate);
        var models = this.Mapper.Map<IEnumerable<TaskModel>>(entities);

        if (parameters is not null && parameters.SortBy != TaskSortFields.None)
        {
            Func<TaskModel, object?> keySelector = parameters.SortBy switch
            {
                TaskSortFields.Name => t => t.Title,
                TaskSortFields.Description => t => t.Description!,
                TaskSortFields.Owner => t => t.OwnerId,
                TaskSortFields.CreatedDate => t => t.CreatedDate,
                TaskSortFields.DueDate => t => t.DueDate!,
                _ => t => t.CreatedDate
            };

            models = parameters.IsDescending ?
                models.OrderByDescending(keySelector) :
                models.OrderBy(keySelector);
        }

        return models;
    }

    #region Combining Predicates

    private static Expression<Func<T, bool>> Combine<T>(
        Expression<Func<T, bool>> first,
        Expression<Func<T, bool>> second)
    {
        // Replace parameters in the second expression with parameters from the first
        var visitor = new ParameterUpdateVisitor(second.Parameters[0], first.Parameters[0]);
        var rewrittenSecond = visitor.Visit(second.Body);

        // Now they share the same 't' parameter, so we can use AndAlso
        return Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(first.Body, rewrittenSecond),
            first.Parameters
        );
    }

    private sealed class ParameterUpdateVisitor(ParameterExpression oldParam, ParameterExpression newParam)
        : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
        {
            // If the current parameter node is the one from the 'second' expression,
            // replace it with the parameter from the 'first' expression.
            // Otherwise, return it as-is.
            return node == oldParam ? newParam : node;
        }
    }

    #endregion

    /// <inheritdoc />
    public async Task ChangeStatusAsync(int taskId, int statusId)
    {
        await this.ValidateStatusAsync(statusId);
        var entity = await this.UnitOfWork.TaskRepository.GetByIdAsync(taskId);
        if (entity is not null)
        {
            entity.StatusId = statusId;
            this.UnitOfWork.TaskRepository.Update(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    /// <inheritdoc />
    public async Task ReassignTaskAsync(int taskId, string? newAssigneeId)
    {
        if (!string.IsNullOrEmpty(newAssigneeId))
        {
            await this.EnsureUserExistsAsync(newAssigneeId);
        }

        var entity = await this.UnitOfWork.TaskRepository.GetByIdAsync(taskId);
        if (entity is not null)
        {
            entity.AssigneeId = newAssigneeId;
            this.UnitOfWork.TaskRepository.Update(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    #endregion

    #region Tag Management

    /// <inheritdoc />
    public async Task AddTagToTaskAsync(int taskId, int tagId)
    {
        var task = await this.UnitOfWork.TaskRepository.GetByIdWithDetailsAsync(taskId);
        var tag = await this.UnitOfWork.TagRepository.GetByIdAsync(tagId);

        if (task != null && tag != null && !task.Tags.Any(t => t.Id == tagId))
        {
            task.Tags.Add(tag);
            await this.UnitOfWork.SaveAsync();
        }
        else
        {
            throw new KeyNotFoundException("Task or Tag not found.");
        }
    }

    /// <inheritdoc />
    public async Task RemoveTagFromTaskAsync(int taskId, int tagId)
    {
        var task = await this.UnitOfWork.TaskRepository.GetByIdWithDetailsAsync(taskId);

        if (task is not null)
        {
            var tagToRemove = task.Tags.FirstOrDefault(t => t.Id == tagId);
            if (tagToRemove is not null)
            {
                _ = task.Tags.Remove(tagToRemove);
                this.UnitOfWork.TaskRepository.Update(task);
                await this.UnitOfWork.SaveAsync();
            }
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TagModel>> GetTaskTagsAsync(int taskId)
    {
        var task = await this.UnitOfWork.TaskRepository.GetByIdWithDetailsAsync(taskId);
        return task is not null ? this.Mapper.Map<IEnumerable<TagModel>>(task.Tags) : [];
    }

    #endregion

    #region Status Metadata

    /// <inheritdoc />
    public async Task<IEnumerable<TaskStatusModel>> GetAllStatusesAsync()
    {
        var statuses = await this.UnitOfWork.TaskStatusRepository.GetAllAsync();
        return this.Mapper.Map<IEnumerable<TaskStatusModel>>(statuses);
    }

    #endregion

    #region Validation

    /// <summary>
    /// Performs business validation for a task model.
    /// </summary>
    /// <param name="model">The task model to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
    /// <exception cref="ArgumentException">Thrown when business rules are violated.</exception>
    private static void ValidateTask(TaskModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentException("Task title cannot be empty.", nameof(model));
        }

        if (model.DueDate.HasValue && model.DueDate.Value < DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Due date cannot be in the past.", nameof(model));
        }

        if (model.TodoListId <= 0)
        {
            throw new ArgumentException("Task must be associated with a valid Todo List.", nameof(model));
        }

        if (model.StatusId <= 0)
        {
            throw new ArgumentException("Task must have a valid status identifier.", nameof(model));
        }
    }
    private static void PrevalidateUser(string? userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User identifier cannot be null or empty.", nameof(userId));
        }
    }

    private static void PrevalidateStatus(int statusId)
    {
        if (statusId <= 0)
        {
            throw new ArgumentException("Invalid status identifier.", nameof(statusId));
        }
    }

    /// <summary>
    /// Validates whether a user exists in the system.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the user identifier is null, empty, or the user does not exist in the database.</exception>
    private async Task ValidateUserAsync(string? userId)
    {
        PrevalidateUser(userId);

        if (await this.UnitOfWork.UserRepository.GetByIdAsync(userId!) is null)
        {
            throw new ArgumentException("Assignee user not found.", nameof(userId));
        }
    }

    /// <summary>
    /// Validates whether a task status exists in the system.
    /// </summary>
    /// <param name="statusId">The identifier of the status to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the status identifier is invalid or does not exist in the database.</exception>
    private async Task ValidateStatusAsync(int statusId)
    {
        PrevalidateStatus(statusId);

        if (await this.UnitOfWork.TaskStatusRepository.GetByIdAsync(statusId) is null)
        {
            throw new ArgumentException("Invalid status identifier.", nameof(statusId));
        }
    }

    #endregion
}
