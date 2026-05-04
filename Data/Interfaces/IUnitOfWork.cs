using System;
using System.Threading.Tasks;

namespace Data.Interfaces;

/// <summary>
/// Defines a contract for the Unit of Work pattern to manage repositories and database transactions.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>/// Gets the repository for to-do lists./// </summary>
    ITodoListRepository TodoListRepository { get; }

    /// <summary>/// Gets the repository for tasks./// </summary>
    ITaskRepository TaskRepository {get; }

    /// <summary>/// Gets the repository for task statuses./// </summary>
    ITaskStatusRepository TaskStatusRepository { get; }

    /// <summary>/// Gets the repository for tags./// </summary>
    ITagRepository TagRepository {get; }

    /// <summary>/// Gets the repository for comments./// </summary>
    ICommentRepository CommentRepository {get; }

    /// <summary>/// Gets the repository for users in the to-do system./// </summary>
    IUserRepository UserRepository {get; }

    /// <summary>/// Gets the repository for list access permissions./// </summary>
    ITodoListAccessRepository TodoListAccessRepository {get; }

    /// <summary>
    /// Asynchronously saves all changes made in this unit of work to the database.
    /// </summary>
    /// <returns>A task representing the asynchronous save operation.</returns>
    Task SaveAsync();
}
