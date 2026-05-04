namespace Business.Models;

/// <summary>
/// Represents a base class for all business models.
/// </summary>
/// <typeparam name="TKey">The type of the model identifier.</typeparam>
public abstract class Model<TKey>
{
    /// <summary>
    /// Gets or sets the unique identifier for the model.
    /// </summary>
    public TKey Id { get; set; } = default!;
}
