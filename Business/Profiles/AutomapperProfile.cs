using AutoMapper;
using Business.Models;
using Business.Services;
using Data.Entities;

namespace Business.Profiles;

/// <summary>
/// Configures the mapping rules between Data Entities and Business DTOs.
/// </summary>
public class AutomapperProfile : Profile
{
    /// <summary>
    /// Creates a new instance of <see cref="AutomapperProfile"/>
    /// </summary>
    public AutomapperProfile()
    {
        _ = this.CreateMap<CommentEntity, CommentModel>()
            .ReverseMap()
            .ForMember(dest => dest.Task, opt => opt.Ignore());

        _ = this.CreateMap<TagEntity, TagModel>()
            .ForMember(dest => dest.IsAssigned, opt => opt.MapFrom(src => src.Tasks.Any()))
            .ReverseMap()
            .ForMember(dest => dest.Tasks, opt => opt.Ignore());

        _ = this.CreateMap<UserEntity, UserModel>()
            .ReverseMap()
            .ForMember(dest => dest.Accesses, opt => opt.Ignore());

        _ = this.CreateMap<TaskStatusEntity, TaskStatusModel>()
            .ReverseMap()
            .ForMember(dest => dest.Tasks, opt => opt.Ignore());

        _ = this.CreateMap<TaskEntity, TaskModel>()
            .ForMember(dest => dest.OwnerId, opt => opt.MapFrom(src =>
                src.TodoList.Accesses
                    .Where(acc => acc.AccessLevel == TodoListService.OwnerAccessLevel)
                    .Select(acc => acc.UserId)
                    .FirstOrDefault()))
            .ReverseMap()
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.TodoList, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Comments, opt => opt.Ignore());

        _ = this.CreateMap<TodoListEntity, TodoListModel>()
            .ReverseMap()
            .ForMember(dest => dest.Tasks, opt => opt.Ignore())
            .ForMember(dest => dest.Accesses, opt => opt.Ignore());

        _ = this.CreateMap<TodoListAccessEntity, TodoListAccessModel>()
            .ReverseMap()
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.TodoList, opt => opt.Ignore());
    }
}
