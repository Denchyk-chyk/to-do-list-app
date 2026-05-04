using WebApp.Models.Display;

namespace WebApp.Models.Combined;

public class ListTasksViewModel
{
    public TodoListItemViewModel List { get; set; } = null!;

    public IEnumerable<TaskItemViewModel> Tasks { get; set; } = [];
}
