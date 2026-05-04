using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="TaskEntity"/>.</summary>
public interface ITaskRepository : ILayeredRepository<TaskEntity, int>, IQueryableRepository<TaskEntity>
{
}
