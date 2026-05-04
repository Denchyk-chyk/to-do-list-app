using System.Linq.Expressions;

namespace Data.Interfaces;

/// <summary>
/// Defines extended search capabilities for repositories, allowing for complex filtering.
/// </summary>
/// <typeparam name="TEntity">The type of the entity to search for.</typeparam>
public interface IQueryableRepository<TEntity> where TEntity : class
{
    #region Filtering Operations

    /// <summary>
    /// Searches for entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition (e.g., x => x.Id == id).</param>
    /// <returns>A collection of entities that satisfy the condition.</returns>
    /// <remarks>
    /// This method performs filtering on the database side (SQL WHERE clause).
    /// </remarks>
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Retrieves a single entity that matches the specified predicate.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The first entity that matches the condition, or null if no such entity is found.</returns>
    Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Checks if any entity exists that matches the specified condition.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>True if at least one entity matches the condition; otherwise, false.</returns>
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

    #endregion
}
