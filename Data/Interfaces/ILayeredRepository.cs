namespace Data.Interfaces;

/// <summary>
/// Defines a contract for repositories that support fetching entities with their child layers.
/// </summary>
/// <typeparam name="TEntity">The type of the entity.</typeparam>
/// <typeparam name="TKey">The type of the entity key.</typeparam>
public interface ILayeredRepository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class
{
    /// <summary>
    /// Gets all entities including their nested child entities.
    /// </summary>
    /// <returns>A collection of entities with details.</returns>
    Task<IEnumerable<TEntity>> GetAllWithDetailsAsync();

    /// <summary>
    /// Gets a specific entity by its identifier including its nested child entities.
    /// </summary>
    /// <param name="id">The identifier of the entity.</param>
    /// <returns>The entity with details if found; otherwise, null.</returns>
    Task<TEntity?> GetByIdWithDetailsAsync(TKey id);
}
