using Data.Entities;

namespace Data.Interfaces;


/// <summary>Defines the repository for <see cref="TaskStatusEntity"/> (CRUD only).</summary>
public interface ITaskStatusRepository : IRepository<TaskStatusEntity, int>
{
}
