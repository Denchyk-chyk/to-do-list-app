using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="TodoListEntity"/>.</summary> 
public interface ITodoListRepository : ILayeredRepository<TodoListEntity, int>, IQueryableRepository<TodoListEntity>
{
}
