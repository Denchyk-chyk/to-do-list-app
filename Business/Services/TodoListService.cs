using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

/// <summary>
/// Implements business logic for managing to-do lists and user permissions.
/// </summary>
public class TodoListService(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseService(unitOfWork, mapper), ITodoListService
{
    #region Access Level Constants

    /// <summary>
    /// Represents the highest level of access, allowing full control over the list and its permissions.
    /// </summary>
    public const string OwnerAccessLevel = "Owner";

    /// <summary>
    /// Represents an intermediate level of access, allowing task management but not permission changes.
    /// </summary>
    public const string EditorAccessLevel = "Editor";

    /// <summary>
    /// Represents the lowest level of access, allowing only viewing of the list and its tasks.
    /// </summary>
    public const string ViewerAccessLevel = "Viewer";

    private static readonly Dictionary<string, int> AccessWeights = new()
    {
        { ViewerAccessLevel, 1 },
        { EditorAccessLevel, 2 },
        { OwnerAccessLevel, 3 }
    };

    #endregion

    #region TodoList CRUD Operations

    /// <inheritdoc />
    public async Task<TodoListModel?> GetListByIdAsync(int listId)
    {
        var entity = await this.UnitOfWork.TodoListRepository.GetByIdAsync(listId);
        return this.Mapper.Map<TodoListModel?>(entity);
    }

    /// <inheritdoc />
    public async Task<TodoListModel> CreateListAsync(TodoListModel model, string ownerId)
    {
        ValidateTodoList(model);
        await this.EnsureUserExistsAsync(ownerId);

        var entity = this.Mapper.Map<TodoListEntity>(model);

        entity.Accesses.Add(new TodoListAccessEntity
        {
            UserId = ownerId,
            AccessLevel = OwnerAccessLevel
        });

        await this.UnitOfWork.TodoListRepository.AddAsync(entity);
        await this.UnitOfWork.SaveAsync();

        return this.Mapper.Map<TodoListModel>(entity);
    }

    /// <inheritdoc />
    public async Task UpdateListAsync(TodoListModel model)
    {
        var entity = this.Mapper.Map<TodoListEntity>(model);
        this.UnitOfWork.TodoListRepository.Update(entity);
        await this.UnitOfWork.SaveAsync();
    }

    /// <inheritdoc />
    public async Task DeleteListAsync(int listId)
    {
        var entity = await this.UnitOfWork.TodoListRepository.GetByIdAsync(listId);
        if (entity != null)
        {
            this.UnitOfWork.TodoListRepository.Delete(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    #endregion

    #region User Access Management

    /// <inheritdoc />
    public async Task<IEnumerable<TodoListModel>> GetUserListsAsync(string userId)
    {
        var accessRecords = await this.UnitOfWork.TodoListAccessRepository
            .FindAsync(a => a.UserId == userId);

        var listIds = accessRecords.Select(a => a.TodoListId).ToList();

        var lists = await this.UnitOfWork.TodoListRepository
            .FindAsync(l => listIds.Contains(l.Id));

        return this.Mapper.Map<IEnumerable<TodoListModel>>(lists);
    }

    /// <inheritdoc />
    public async Task ShareListAsync(int listId, string targetUserId, string accessLevel)
    {
        await this.ValidateUserAccessSharingParametersAsync(targetUserId, accessLevel);
        await this.EnsureUserExistsAsync(targetUserId);

        var existingAccess = await this.UnitOfWork.TodoListAccessRepository
            .SingleOrDefaultAsync(a => a.TodoListId == listId && a.UserId == targetUserId);

        if (existingAccess != null)
        {
            existingAccess.AccessLevel = accessLevel;
            this.UnitOfWork.TodoListAccessRepository.Update(existingAccess);
        }
        else
        {
            await this.UnitOfWork.TodoListAccessRepository.AddAsync(new TodoListAccessEntity
            {
                TodoListId = listId,
                UserId = targetUserId,
                AccessLevel = accessLevel
            });
        }

        await this.UnitOfWork.SaveAsync();
    }

    /// <inheritdoc />
    public async Task RevokeAccessAsync(int listId, string userId)
    {
        var access = await this.UnitOfWork.TodoListAccessRepository
            .SingleOrDefaultAsync(a => a.TodoListId == listId && a.UserId == userId);

        if (access != null && access.AccessLevel != OwnerAccessLevel)
        {
            this.UnitOfWork.TodoListAccessRepository.Delete(access);
            await this.UnitOfWork.SaveAsync();
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TodoListAccessModel>> GetListAccessorsAsync(int listId)
    {
        var accesses = await this.UnitOfWork.TodoListAccessRepository
            .FindAsync(a => a.TodoListId == listId);

        return this.Mapper.Map<IEnumerable<TodoListAccessModel>>(accesses);
    }

    /// <inheritdoc />
    public async Task<bool> HasAccessAsync(string userId, int listId, string requiredLevel)
    {
        var access = await this.UnitOfWork.TodoListAccessRepository
            .SingleOrDefaultAsync(a => a.TodoListId == listId && a.UserId == userId);

        if (access == null)
        {
            return false;
        }

        _ = AccessWeights.TryGetValue(access.AccessLevel, out var accessLevelWeight);
        _ = AccessWeights.TryGetValue(requiredLevel, out int requiredLevelWeight);

        return accessLevelWeight >= requiredLevelWeight;
    }

    #endregion

    #region Validation

    private static void PrevalidateUserAccessSharingParametersAsync(string targetUserId, string accessLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(accessLevel);

        if (!AccessWeights.ContainsKey(accessLevel))
        {
            throw new ArgumentException($"Invalid access level: '{accessLevel}'. Allowed levels are: {string.Join(", ", AccessWeights.Keys)}.", accessLevel);
        }
    }

    /// <summary>
    /// Validates parameters for sharing access, ensuring the target user exists and the access level is valid.
    /// </summary>
    /// <param name="targetUserId">The unique identifier of the user to grant access to.</param>
    /// <param name="accessLevel">The level of access to be granted (e.g., Viewer, Editor, Owner).</param>
    /// <exception cref="ArgumentNullException">Thrown when targetUserId or accessLevel is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the access level is invalid or the user does not exist.</exception>
    private async Task ValidateUserAccessSharingParametersAsync(string targetUserId, string accessLevel)
    {
        PrevalidateUserAccessSharingParametersAsync(targetUserId, accessLevel);

        if (await this.UnitOfWork.UserRepository.GetByIdAsync(targetUserId) is null)
        {
            throw new ArgumentException($"User with ID '{targetUserId}' was not found.", targetUserId);
        }
    }

    /// <summary>
    /// Performs business validation for a to-do list model.
    /// </summary>
    /// <param name="model">The to-do list model to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the to-do list title is empty or consists only of white-space characters.</exception>
    private static void ValidateTodoList(TodoListModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentException("To-do list title cannot be empty.", nameof(model));
        }
    }

    #endregion
}
