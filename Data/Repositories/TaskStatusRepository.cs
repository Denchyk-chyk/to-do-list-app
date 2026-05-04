using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD operations for the <see cref="TaskStatusEntity"/> using Entity Framework Core.
/// </summary>
public class TaskStatusRepository(TodoListDbContext context) : Repository(context), ITaskStatusRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TaskStatusEntity>> GetAllAsync()
    {
        return await this.Context.TaskStatuses
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TaskStatusEntity?> GetByIdAsync(int id)
    {
        return await this.Context.TaskStatuses
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(TaskStatusEntity entity)
    {
        await this.Context.TaskStatuses
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(TaskStatusEntity entity)
    {
        this.Context.TaskStatuses.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(TaskStatusEntity entity)
    {
        this.Context.TaskStatuses.Remove(entity);
    }
}
