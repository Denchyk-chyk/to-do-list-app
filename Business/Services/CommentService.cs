using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

/// <summary>
/// Implements business logic for managing task comments and discussions.
/// </summary>
public class CommentService(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseService(unitOfWork, mapper), ICommentService
{
    #region Comment Lifecycle

    /// <inheritdoc />
    public async Task<CommentModel> AddCommentAsync(CommentModel model)
    {
        ValidateComment(model);
        await this.EnsureUserExistsAsync(model.AuthorId);

        var entity = this.Mapper.Map<CommentEntity>(model);

        entity.CreatedDate = DateTime.UtcNow;

        await this.UnitOfWork.CommentRepository.AddAsync(entity);
        await this.UnitOfWork.SaveAsync();

        return this.Mapper.Map<CommentModel>(entity);
    }

    /// <inheritdoc />
    public async Task UpdateCommentAsync(int commentId, string newText)
    {
        var entity = await this.UnitOfWork.CommentRepository.GetByIdAsync(commentId);

        if (entity != null)
        {
            entity.Text = newText;
            this.UnitOfWork.CommentRepository.Update(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    /// <inheritdoc />
    public async Task DeleteCommentAsync(int commentId)
    {
        var entity = await this.UnitOfWork.CommentRepository.GetByIdAsync(commentId);

        if (entity != null)
        {
            this.UnitOfWork.CommentRepository.Delete(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    #endregion

    #region Retrieval & Filtering

    /// <inheritdoc />
    public async Task<IEnumerable<CommentModel>> GetCommentsByTaskIdAsync(int taskId)
    {
        var entities = await this.UnitOfWork.CommentRepository
            .FindAsync(c => c.TaskId == taskId);

        var orderedEntities = entities.OrderBy(c => c.CreatedDate);

        return this.Mapper.Map<IEnumerable<CommentModel>>(orderedEntities);
    }

    /// <inheritdoc />
    public async Task<CommentModel?> GetCommentByIdAsync(int commentId)
    {
        var entity = await this.UnitOfWork.CommentRepository.GetByIdAsync(commentId);
        return this.Mapper.Map<CommentModel?>(entity);
    }

    #endregion

    #region Validation

    /// <summary>
    /// Performs business validation for a comment model.
    /// </summary>
    /// <param name="model">The comment model to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
    /// <exception cref="ArgumentException">Thrown when business rules are violated.</exception>
    private static void ValidateComment(CommentModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.Text))
        {
            throw new ArgumentException("Comment text cannot be empty.", nameof(model));
        }

        if (model.TaskId <= 0)
        {
            throw new ArgumentException("Comment must be associated with a valid Task.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(model.AuthorId))
        {
            throw new ArgumentException("Comment must have an author.", nameof(model));
        }
    }

    #endregion
}
