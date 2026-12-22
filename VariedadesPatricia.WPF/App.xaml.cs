using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using VariedadesPatricia.WPF.Views;
using VariedadesPatricia.Infrastructure;

namespace VariedadesPatricia.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        public static IHost? AppHost { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var builder = Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder();

            // Registros de servicios
            ConfigureServices(builder.Services);

            AppHost = builder.Build();
            AppHost.Start();

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (AppHost is not null)
            {
                await AppHost.StopAsync();
                AppHost.Dispose();
            }

            base.OnExit(e);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Infraestructura
            services.AddInfrastructure();

            //Registrar ventanas
            services.AddSingleton<MainWindow>();
        }
    }

}
