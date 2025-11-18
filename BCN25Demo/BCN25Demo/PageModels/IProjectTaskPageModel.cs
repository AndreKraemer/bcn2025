using BCN25Demo.Models;
using CommunityToolkit.Mvvm.Input;

namespace BCN25Demo.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}