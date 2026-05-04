using Data.Entities;

namespace Data.Interfaces;

/// <summary>Defines the repository for <see cref="UserEntity"/>.</summary>
public interface IUserRepository : ILayeredRepository<UserEntity, string>
{
}
