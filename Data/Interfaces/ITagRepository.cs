using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="TagEntity"/>.</summary>
public interface ITagRepository : ILayeredRepository<TagEntity, int>, IQueryableRepository<TagEntity>
{
}
