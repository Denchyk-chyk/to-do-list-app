using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD and layered data access operations for the <see cref="TaskEntity"/>.
/// </summary>
public class TaskRepository(TodoListDbContext context) : Repository(context), ITaskRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TaskEntity>> GetAllAsync()
    {
        return await this.Context.Tasks
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TaskEntity?> GetByIdAsync(int id)
    {
        return await this.Context.Tasks
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .FirstOrDefaultAsync(t => t.Id == id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TaskEntity>> GetAllWithDetailsAsync()
    {
        return await this.Context.Tasks
            .Include(t => t.Status)
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TaskEntity?> GetByIdWithDetailsAsync(int id)
    {
        return await this.Context.Tasks
            .Include(t => t.Status)
            .Include(t => t.TodoList)
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .FirstOrDefaultAsync(t => t.Id == id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(TaskEntity entity)
    {
        await this.Context.Tasks
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(TaskEntity entity)
    {
        this.Context.Tasks.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(TaskEntity entity)
    {
        this.Context.Tasks.Remove(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskEntity>> FindAsync(Expression<Func<TaskEntity, bool>> predicate)
    {
        return await this.Context.Tasks
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TaskEntity?> SingleOrDefaultAsync(Expression<Func<TaskEntity, bool>> predicate)
    {
        return await this.Context.Tasks
            .Include(t => t.TodoList)
                .ThenInclude(l => l.Accesses)
            .FirstOrDefaultAsync(predicate)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> AnyAsync(Expression<Func<TaskEntity, bool>> predicate)
    {
        return await this.Context.Tasks
            .AnyAsync(predicate)
            .ConfigureAwait(false);
    }
}
