using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD and layered data access operations for the <see cref="TagEntity"/>.
/// </summary>
public class TagRepository(TodoListDbContext context) : Repository(context), ITagRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TagEntity>> GetAllAsync()
    {
        return await this.Context.Tags
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TagEntity?> GetByIdAsync(int id)
    {
        return await this.Context.Tags
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TagEntity>> GetAllWithDetailsAsync()
    {
        return await this.Context.Tags
            .Include(t => t.Tasks)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TagEntity?> GetByIdWithDetailsAsync(int id)
    {
        return await this.Context.Tags
            .Include(t => t.Tasks)
            .FirstOrDefaultAsync(t => t.Id == id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(TagEntity entity)
    {
        await this.Context.Tags
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(TagEntity entity)
    {
        this.Context.Tags.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(TagEntity entity)
    {
        this.Context.Tags.Remove(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TagEntity>> FindAsync(Expression<Func<TagEntity, bool>> predicate)
    {
        return await this.Context.Tags
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TagEntity?> SingleOrDefaultAsync(Expression<Func<TagEntity, bool>> predicate)
    {
        return await this.Context.Tags
            .FirstOrDefaultAsync(predicate)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> AnyAsync(Expression<Func<TagEntity, bool>> predicate)
    {
        return await this.Context.Tags
            .AnyAsync(predicate)
            .ConfigureAwait(false);
    }
}
