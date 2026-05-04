using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="TodoListAccessEntity"/> (CRUD only).</summary>
public interface ITodoListAccessRepository : IRepository<TodoListAccessEntity, int>, IQueryableRepository<TodoListAccessEntity>
{
}
