using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VariedadesPatricia.Presentation.Services;
using VariedadesPatricia.Presentation.ViewModels.Base;

namespace VariedadesPatricia.Presentation.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private ViewModelBase? _currentView;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.CurrentViewChanged += NavigationService_CurrentViewChanged;
        
        // Vista inicial por defecto
        _navigationService.NavigateTo<DashboardViewModel>();
    }

    private void NavigationService_CurrentViewChanged()
    {
        CurrentView = _navigationService.CurrentView;
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        _navigationService.NavigateTo<DashboardViewModel>();
    }

    // A medida que añadamos más módulos (Ventas, Inventario), añadiremos los comandos de navegación aquí.
}
