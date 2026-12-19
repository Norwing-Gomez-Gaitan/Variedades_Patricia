using Microsoft.Extensions.DependencyInjection;
using VariedadesPatricia.Presentation.Services;
using VariedadesPatricia.Presentation.ViewModels;
using VariedadesPatricia.Presentation.Views;

namespace VariedadesPatricia.Presentation.DependencyInjection;

public static class PresentationServiceExtensions
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection services)
    {
        // Servicios UI
        services.AddSingleton<INavigationService, NavigationService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<DashboardViewModel>();

        // Views (Solo la MainWindow necesita ser resuelta por DI manualmente al inicio)
        services.AddSingleton<MainWindow>();

        return services;
    }
}
