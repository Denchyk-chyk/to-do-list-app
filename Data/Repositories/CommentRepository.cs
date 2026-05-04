using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD operations for the <see cref="CommentEntity"/> using Entity Framework Core.
/// </summary>
public class CommentRepository(TodoListDbContext context) : Repository(context), ICommentRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<CommentEntity>> GetAllAsync()
    {
        return await this.Context.Comments
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<CommentEntity?> GetByIdAsync(int id)
    {
        return await this.Context.Comments
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(CommentEntity entity)
    {
        await this.Context.Comments
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(CommentEntity entity)
    {
        this.Context.Comments.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(CommentEntity entity)
    {
        this.Context.Comments.Remove(entity);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CommentEntity>> FindAsync(Expression<Func<CommentEntity, bool>> predicate)
    {
        return await this.Context.Comments
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<CommentEntity?> SingleOrDefaultAsync(Expression<Func<CommentEntity, bool>> predicate)
    {
        return await this.Context.Comments
            .FirstOrDefaultAsync(predicate)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<bool> AnyAsync(Expression<Func<CommentEntity, bool>> predicate)
    {
        return await this.Context.Comments
            .AnyAsync(predicate)
            .ConfigureAwait(false);
    }
}
