using Data.Contexts;
using Data.Interfaces;

namespace Data.Repositories;

/// <summary>
/// Implements the Unit of Work pattern to coordinate repositories and manage transactions.
/// </summary>
public class UnitOfWork(
    TodoListDbContext context,
    TaskDomain taskDomain,
    SocialDomain socialDomain,
    ListDomain listDomain) : IUnitOfWork
{
    private readonly TodoListDbContext context = context;

    private bool disposed;

    /// <inheritdoc/>
    public ITodoListRepository TodoListRepository { get; } = listDomain.TodoLists;

    /// <inheritdoc/>
    public ITaskRepository TaskRepository { get; } = taskDomain.Tasks;

    /// <inheritdoc/>
    public ITaskStatusRepository TaskStatusRepository { get; } = taskDomain.Statuses;

    /// <inheritdoc/>
    public ITagRepository TagRepository { get; } = taskDomain.Tags;

    /// <inheritdoc/>
    public ICommentRepository CommentRepository { get; } = socialDomain.Comments;

    /// <inheritdoc/>
    public IUserRepository UserRepository { get; } = socialDomain.Users;

    /// <inheritdoc/>
    public ITodoListAccessRepository TodoListAccessRepository { get; } = listDomain.Accesses;

    /// <inheritdoc/>
    public async Task SaveAsync() => await this.context.SaveChangesAsync().ConfigureAwait(false);

    /// <inheritdoc/>
    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases unmanaged and optionally managed resources.
    /// </summary>
    /// <param name="disposing">True to release both managed and unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.context.Dispose();
            }

            this.disposed = true;
        }
    }
}

/// <summary>
/// Represents a domain container for task-related repositories.
/// Simplifies dependency injection by grouping task, status, and tag management.
/// </summary>
/// <param name="Tasks">Repository for managing individual tasks.</param>
/// <param name="Statuses">Repository for managing task execution statuses.</param>
/// <param name="Tags">Repository for categorizing tasks via tags.</param>
public record TaskDomain(
    ITaskRepository Tasks,
    ITaskStatusRepository Statuses,
    ITagRepository Tags);

/// <summary>
/// Represents a domain container for social and user-related repositories.
/// Groups repositories responsible for user data and interactive content like comments.
/// </summary>
/// <param name="Comments">Repository for managing task comments.</param>
/// <param name="Users">Repository for managing system users and profiles.</param>
public record SocialDomain(
    ICommentRepository Comments,
    IUserRepository Users);

/// <summary>
/// Represents a domain container for list management and access control.
/// Coordinates repositories for to-do lists and their sharing/permissions.
/// </summary>
/// <param name="TodoLists">Repository for managing to-do lists.</param>
/// <param name="Accesses">Repository for managing shared access and permissions to lists.</param>
public record ListDomain(
    ITodoListRepository TodoLists,
    ITodoListAccessRepository Accesses);
