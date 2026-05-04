namespace Data.Entities;

/// <summary>
/// Provides a base implementation for all domain entities with a generic primary key.
/// </summary>
/// <typeparam name="TKey">The type of the primary key (e.g., int, Guid, string).</typeparam>
public abstract class BaseEntity<TKey>
{
    /// <summary>
    /// Gets or sets the unique identifier for this entity.
    /// </summary>
    /// <remarks>
    /// This property serves as the primary key in the database.
    /// </remarks>
    public TKey Id { get; set; } = default!;
}
