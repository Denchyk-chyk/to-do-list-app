namespace Data.Entities;

/// <summary>
/// Represents a user reference in the TodoList database, linked by ID to the identity system.
/// </summary>
public class UserEntity : BaseEntity<string>
{
    /// <summary>
    /// Gets the collection of permissions this user has across various to-do lists.
    /// </summary>
    public virtual ICollection<TodoListAccessEntity> Accesses { get; } = [];
}
