using AutoMapper;
using Business.Models;
using WebApp.Models.Combined;
using WebApp.Models.Display;
using WebApp.Models.Input;
using WebApp.Services;

namespace WebApp.Infrastructure;

/// <summary>
/// Configures the mapping rules between Business Models and View Models.
/// </summary>
public class AutomapperProfile : Profile
{
    /// <summary>
    /// Creates a new instance of <see cref="AutomapperProfile"/>
    /// </summary>
    public AutomapperProfile()
    {
        _ = this.CreateMap<TodoListModel, TodoListItemViewModel>().ReverseMap();

        _ = this.CreateMap<TodoListModel, TodoListViewModel>().ReverseMap();

        _ = this.CreateMap<TaskModel, TaskViewModel>().ReverseMap();

        _ = this.CreateMap<TaskModel, TaskItemViewModel>()
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src =>
                src.StatusId == ApiConstants.TaskStatuses[ApiConstants.CompletedTaskStatus]))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src =>
                src.StatusId != ApiConstants.TaskStatuses[ApiConstants.CompletedTaskStatus] &&
                src.DueDate.HasValue &&
                src.DueDate.Value.Date < DateTime.Today))
            .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src =>
                src.DueDate.HasValue ? src.DueDate.Value.ToShortDateString() : "No deadline"));

        _ = this.CreateMap<TagModel, TagViewModel>().ReverseMap();

        _ = this.CreateMap<TagModel, TagItemViewModel>().ReverseMap();

        _ = this.CreateMap<TagModel, TagIFilterViewModel>().ReverseMap();

        _ = this.CreateMap<CommentModel, CommentViewModel>().ReverseMap();

        _ = this.CreateMap<CommentModel, CommentItemViewModel>().ReverseMap();

        _ = this.CreateMap<TaskQueryParametersViewModel, TaskQueryParameters>()
            .ForMember(dest => dest.Statuses, opt => opt.MapFrom(src => src.Statuses.Select(s => ApiConstants.TaskStatuses[s])))
            .ForMember(dest => dest.TagIds, opt => opt.MapFrom(src => src.Tags.Where(t => t.IsSelected).Select(t => t.Id)))
            .ForMember(dest => dest.SortBy, opt => opt.MapFrom(src => (TaskSortFields)src.SortBy));
    }
}
