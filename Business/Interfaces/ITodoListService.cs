using Business.Models;

namespace Business.Interfaces;

/// <summary>
/// Defines the business contract for managing to-do lists and user access permissions.
/// </summary>
public interface ITodoListService
{
    #region TodoList CRUD Operations

    /// <summary>
    /// Retrieves a specific to-do list by its unique identifier.
    /// </summary>
    /// <param name="listId">The unique identifier of the list.</param>
    /// <returns>A <see cref="TodoListModel"/> if found; otherwise, null.</returns>
    Task<TodoListModel?> GetListByIdAsync(int listId);

    /// <summary>
    /// Creates a new to-do list and automatically assigns the creator as the 'Owner'.
    /// </summary>
    /// <param name="model">The to-do list data model.</param>
    /// <param name="ownerId">The unique identifier of the user creating the list.</param>
    /// <returns>The created <see cref="TodoListModel"/>.</returns>
    Task<TodoListModel> CreateListAsync(TodoListModel model, string ownerId);

    /// <summary>
    /// Updates the properties (title, description) of an existing to-do list.
    /// </summary>
    /// <param name="model">The model containing updated information.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateListAsync(TodoListModel model);

    /// <summary>
    /// Deletes a to-do list and all associated tasks and access records.
    /// </summary>
    /// <param name="listId">The unique identifier of the list to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteListAsync(int listId);

    #endregion

    #region User Access Management

    /// <summary>
    /// Retrieves all to-do lists that a specific user has access to.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>A collection of to-do lists accessible by the user.</returns>
    Task<IEnumerable<TodoListModel>> GetUserListsAsync(string userId);

    /// <summary>
    /// Grants access to a to-do list for another user.
    /// </summary>
    /// <param name="listId">The unique identifier of the list.</param>
    /// <param name="targetUserId">The unique identifier of the user to grant access to.</param>
    /// <param name="accessLevel">The level of access (e.g., "Viewer", "Editor").</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ShareListAsync(int listId, string targetUserId, string accessLevel);

    /// <summary>
    /// Revokes a user's access to a specific to-do list.
    /// </summary>
    /// <param name="listId">The unique identifier of the list.</param>
    /// <param name="userId">The unique identifier of the user whose access is being revoked.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RevokeAccessAsync(int listId, string userId);

    /// <summary>
    /// Retrieves a list of all users and their access levels for a specific to-do list.
    /// </summary>
    /// <param name="listId">The unique identifier of the list.</param>
    /// <returns>A collection of access models for the specified list.</returns>
    Task<IEnumerable<TodoListAccessModel>> GetListAccessorsAsync(int listId);

    #endregion

    #region Permission Validation

    /// <summary>
    /// Checks if a user has a specific level of access to a to-do list.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="listId">The unique identifier of the list.</param>
    /// <param name="requiredLevel">The minimum access level required for the operation.</param>
    /// <returns>True if the user has sufficient permissions; otherwise, false.</returns>
    Task<bool> HasAccessAsync(string userId, int listId, string requiredLevel);

    #endregion
}
