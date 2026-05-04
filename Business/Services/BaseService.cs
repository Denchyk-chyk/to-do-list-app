using AutoMapper;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

/// <summary>
/// Provides a base implementation for business services with shared dependencies.
/// </summary>
public abstract class BaseService(IUnitOfWork unitOfWork, IMapper mapper)
{
    /// <summary>
    /// Gets the unit of work to access repositories and manage transactions.
    /// </summary>
    protected IUnitOfWork UnitOfWork { get; } = unitOfWork;

    /// <summary>
    /// Gets the mapper for transforming between entities and business models.
    /// </summary>
    protected IMapper Mapper { get; } = mapper;

    /// <summary>
    /// Ensures that a user identity exists in the business database.
    /// Implements the "Lazy Creation" strategy.
    /// </summary>
    /// <param name="userId">The unique identifier from Identity system.</param>
    protected async Task EnsureUserExistsAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        var user = await this.UnitOfWork.UserRepository.GetByIdAsync(userId);

        if (user == null)
        {
            await this.UnitOfWork.UserRepository.AddAsync(new UserEntity
            {
                Id = userId
            });
        }
    }
}
