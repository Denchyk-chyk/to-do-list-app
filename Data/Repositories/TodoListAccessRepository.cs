using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD operations for the <see cref="TodoListAccessEntity"/> using Entity Framework Core.
/// </summary>
public class TodoListAccessRepository(TodoListDbContext context) : Repository(context), ITodoListAccessRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TodoListAccessEntity>> GetAllAsync()
    {
        return await this.Context.TodoListAccesses
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TodoListAccessEntity?> GetByIdAsync(int id)
    {
        return await this.Context.TodoListAccesses
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(TodoListAccessEntity entity)
    {
        await this.Context.TodoListAccesses
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(TodoListAccessEntity entity)
    {
        this.Context.TodoListAccesses.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(TodoListAccessEntity entity)
    {
        this.Context.TodoListAccesses.Remove(entity);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TodoListAccessEntity>> FindAsync(Expression<Func<TodoListAccessEntity, bool>> predicate)
    {
        return await this.Context.TodoListAccesses
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TodoListAccessEntity?> SingleOrDefaultAsync(Expression<Func<TodoListAccessEntity, bool>> predicate)
    {
        return await this.Context.TodoListAccesses
            .FirstOrDefaultAsync(predicate)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<bool> AnyAsync(Expression<Func<TodoListAccessEntity, bool>> predicate)
    {
        return await this.Context.TodoListAccesses
            .AnyAsync(predicate)
            .ConfigureAwait(false);
    }
}
