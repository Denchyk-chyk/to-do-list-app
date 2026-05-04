using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

/// <summary>
/// Provides CRUD and layered data access operations for the <see cref="UserEntity"/>.
/// </summary>
public class UserRepository(TodoListDbContext context) : Repository(context), IUserRepository
{
    /// <inheritdoc/>
    public async Task<IEnumerable<UserEntity>> GetAllAsync()
    {
        return await this.Context.Users
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<UserEntity?> GetByIdAsync(string id)
    {
        return await this.Context.Users
            .FindAsync(id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<UserEntity>> GetAllWithDetailsAsync()
    {
        return await this.Context.Users
            .Include(u => u.Accesses)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<UserEntity?> GetByIdWithDetailsAsync(string id)
    {
        return await this.Context.Users
            .Include(u => u.Accesses)
            .FirstOrDefaultAsync(u => u.Id == id)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddAsync(UserEntity entity)
    {
        await this.Context.Users
            .AddAsync(entity)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Update(UserEntity entity)
    {
        this.Context.Users.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(UserEntity entity)
    {
        this.Context.Users.Remove(entity);
    }
}
