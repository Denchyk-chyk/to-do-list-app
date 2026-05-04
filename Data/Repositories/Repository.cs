using Data.Contexts;

namespace Data.Repositories;

/// <summary>
/// Provides a base implementation for generic CRUD operations for a specific context.
/// </summary>
public abstract class Repository(TodoListDbContext context)
{
    /// <summary>
    /// Instance <see cref="TodoListDbContext"/> of used by repository
    /// </summary>
    protected TodoListDbContext Context { get; }  = context;
}
