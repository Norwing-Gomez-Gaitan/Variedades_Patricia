using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VariedadesPatricia.Infrastructure.Persistence;

namespace VariedadesPatricia.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services)
        {
            string carpetaBaseDatos = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VariedadesPatricia",
                "Database");

            Directory.CreateDirectory(carpetaBaseDatos);

            string rutaBaseDatos = Path.Combine(
                carpetaBaseDatos,
                "VariedadesPatricia.db");

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                $"Data Source={rutaBaseDatos};Default Timeout=30"));

            return services;
        }
    }
}
