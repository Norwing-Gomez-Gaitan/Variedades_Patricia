using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using VariedadesPatricia.Application.Interfaces;
using VariedadesPatricia.Application.Services;

namespace VariedadesPatricia.Application.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IReporteService, ReporteService>();

        // Registrar FluentValidation
        services.AddValidatorsFromAssemblyContaining<VariedadesPatricia.Application.Validators.CrearProductoValidator>();

        return services;
    }
}
