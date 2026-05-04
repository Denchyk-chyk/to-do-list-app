using System.Text.RegularExpressions;
using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

/// <summary>
/// Implements business logic for managing the global dictionary of task tags.
/// </summary>
public partial class TagService(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseService(unitOfWork, mapper), ITagService
{
    #region HEX Color

    private const string HexPattern = @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$";

    [GeneratedRegex(HexPattern)]
    private static partial Regex HexRegex();

    #endregion

    #region Tag Management

    /// <inheritdoc />
    public async Task<TagModel?> GetTagByIdAsync(int tagId)
    {
        var entity = await this.UnitOfWork.TagRepository.GetByIdWithDetailsAsync(tagId);
        return this.Mapper.Map<TagModel?>(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TagModel>> GetAllTagsAsync()
    {
        var entities = await this.UnitOfWork.TagRepository.GetAllWithDetailsAsync();
        return this.Mapper.Map<IEnumerable<TagModel>>(entities);
    }

    /// <inheritdoc />
    public async Task<TagModel> CreateTagAsync(TagModel model)
    {
        ValidateTag(model);
        var entity = this.Mapper.Map<TagEntity>(model);

        await this.UnitOfWork.TagRepository.AddAsync(entity);
        await this.UnitOfWork.SaveAsync();

        return this.Mapper.Map<TagModel>(entity);
    }

    /// <inheritdoc />
    public async Task UpdateTagAsync(TagModel model)
    {
        ValidateTag(model);
        var entity = this.Mapper.Map<TagEntity>(model);

        this.UnitOfWork.TagRepository.Update(entity);
        await this.UnitOfWork.SaveAsync();
    }

    /// <inheritdoc />
    public async Task DeleteTagAsync(int tagId)
    {
        var entity = await this.UnitOfWork.TagRepository.GetByIdWithDetailsAsync(tagId);

        if (entity != null && entity.Tasks.Count == 0)
        {
            this.UnitOfWork.TagRepository.Delete(entity);
            await this.UnitOfWork.SaveAsync();
        }
    }

    #endregion

    #region Search

    /// <inheritdoc />
    public async Task<IEnumerable<TagModel>> SearchTagsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return [];
        }

        var entities = await this.UnitOfWork.TagRepository
            .FindAsync(t => t.Name.Contains(searchTerm));

        return this.Mapper.Map<IEnumerable<TagModel>>(entities);
    }

    #endregion

    #region Validation

    /// <summary>
    /// Performs business validation for a tag model.
    /// </summary>
    /// <param name="model">The tag model to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
    /// <exception cref="ArgumentException">Thrown when business rules are violated.</exception>
    private static void ValidateTag(TagModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            throw new ArgumentException("Tag name cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(model.Color) || !HexRegex().IsMatch(model.Color))
        {
            throw new ArgumentException("Tag color must be in a valid HEX format (e.g., #FF0000 or #F00).", nameof(model));
        }
    }

    #endregion
}
