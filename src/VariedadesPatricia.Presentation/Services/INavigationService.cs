using VariedadesPatricia.Presentation.ViewModels.Base;

namespace VariedadesPatricia.Presentation.Services;

public interface INavigationService
{
    ViewModelBase? CurrentView { get; }
    void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;
    event Action? CurrentViewChanged;
}
