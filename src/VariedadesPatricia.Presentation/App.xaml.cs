using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VariedadesPatricia.Application.DependencyInjection;
using VariedadesPatricia.Infrastructure.DependencyInjection;
using VariedadesPatricia.Infrastructure.Persistence;
using VariedadesPatricia.Presentation.DependencyInjection;
using VariedadesPatricia.Presentation.Views;

namespace VariedadesPatricia.Presentation;

public partial class App : System.Windows.Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((hostContext, services) =>
            {
                string connectionString = "Data Source=VariedadesPatricia.db";

                // Capas inferiores
                services.AddInfrastructureServices(connectionString);
                services.AddApplicationServices();

                // Capa Presentación
                services.AddPresentationServices();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        await AppHost!.StartAsync();

        // Inicializar WAL Mode (protección anti-cortes de luz)
        using (var scope = AppHost.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.EnsureCreated();
            dbContext.ActivarWalMode();
        }

        // Mostrar ventana principal
        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();
        AppHost.Dispose();

        base.OnExit(e);
    }
}
