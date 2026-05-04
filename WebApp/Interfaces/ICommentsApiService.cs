using Business.Models;

namespace WebApp.Interfaces;

/// <summary>
/// Defines the API service operations for managing task comments.
/// </summary>
/// <typeparam name="TModel">The type of the model, which must inherit from Model with an integer ID.</typeparam>
public interface ICommentsApiService : IBaseApiService<CommentModel>, ICreateApiService<CommentModel>, IGetByTaskApiService<CommentModel>
{
}
