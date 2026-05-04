using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="CommentEntity"/> (CRUD only).</summary>
public interface ICommentRepository : IRepository<CommentEntity, int>, IQueryableRepository<CommentEntity>
{
}
