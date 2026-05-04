using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD and layered data access operations for the <see cref="TodoListEntity"/>.
/// </summary>
public class TodoListRepository(TodoListDbContext context) : Repository(context), ITodoListRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TodoListEntity>> GetAllAsync()
    {
        return await this.Context.TodoLists
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TodoListEntity?> GetByIdAsync(int id)
    {
        return await this.Context.TodoLists
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TodoListEntity>> GetAllWithDetailsAsync()
    {
        return await this.Context.TodoLists
            .Include(l => l.Tasks)
            .Include(l => l.Accesses)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TodoListEntity?> GetByIdWithDetailsAsync(int id)
    {
        return await this.Context.TodoLists
            .Include(l => l.Tasks)
            .Include(l => l.Accesses)
            .FirstOrDefaultAsync(l => l.Id == id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(TodoListEntity entity)
    {
        await this.Context.TodoLists
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(TodoListEntity entity)
    {
        this.Context.TodoLists.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(TodoListEntity entity)
    {
        this.Context.TodoLists.Remove(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TodoListEntity>> FindAsync(Expression<Func<TodoListEntity, bool>> predicate)
    {
        return await this.Context.TodoLists
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TodoListEntity?> SingleOrDefaultAsync(Expression<Func<TodoListEntity, bool>> predicate)
    {
        return await this.Context.TodoLists
            .FirstOrDefaultAsync(predicate)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> AnyAsync(Expression<Func<TodoListEntity, bool>> predicate)
    {
        return await this.Context.TodoLists
            .AnyAsync(predicate)
            .ConfigureAwait(false);
    }
}
