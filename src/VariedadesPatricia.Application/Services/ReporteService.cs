using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Reporte;
using VariedadesPatricia.Application.Interfaces;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Interfaces;

namespace VariedadesPatricia.Application.Services;

public class ReporteService : IReporteService
{
    private readonly IUnitOfWork _uow;

    public ReporteService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<ResumenDiarioDto>> ObtenerResumenDiarioAsync(DateTime fecha, CancellationToken cancellationToken = default)
    {
        try
        {
            var inicio = fecha.Date;
            var fin = inicio.AddDays(1).AddTicks(-1);

            var ventas = await _uow.Ventas.ObtenerPorFechaAsync(inicio, fin, cancellationToken);
            var ventasCompletadas = ventas.Where(v => v.Estado == EstadoVenta.Completada).ToList();

            var totalIngresos = ventasCompletadas.Sum(v => v.Total);
            var totalDescuentos = ventasCompletadas.Sum(v => v.Descuento);
            var productosVendidos = ventasCompletadas.SelectMany(v => v.Detalles).Sum(d => d.Cantidad);
            var ticketPromedio = ventasCompletadas.Count > 0 ? totalIngresos / ventasCompletadas.Count : 0;

            // Top 5 productos más vendidos
            var topProductos = ventasCompletadas
                .SelectMany(v => v.Detalles)
                .GroupBy(d => new { d.ProductoId, Nombre = d.Producto?.Nombre ?? string.Empty })
                .Select(g => new ProductoMasVendidoDto(
                    g.Key.ProductoId,
                    g.Key.Nombre,
                    g.Sum(d => d.Cantidad),
                    g.Sum(d => d.Subtotal)))
                .OrderByDescending(p => p.CantidadVendida)
                .Take(5)
                .ToList()
                .AsReadOnly();

            var resumen = new ResumenDiarioDto(
                fecha.Date,
                ventasCompletadas.Count,
                totalIngresos,
                totalDescuentos,
                productosVendidos,
                ticketPromedio,
                topProductos);

            return Result.Success(resumen);
        }
        catch (Exception ex)
        {
            return Result.Failure<ResumenDiarioDto>($"Error al generar resumen: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ResumenDiarioDto>>> ObtenerResumenPorRangoAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default)
    {
        try
        {
            var resultados = new List<ResumenDiarioDto>();
            for (var fecha = desde.Date; fecha <= hasta.Date; fecha = fecha.AddDays(1))
            {
                var resumenResult = await ObtenerResumenDiarioAsync(fecha, cancellationToken);
                if (resumenResult.IsSuccess && resumenResult.Value is not null)
                    resultados.Add(resumenResult.Value);
            }
            return Result.Success<IReadOnlyList<ResumenDiarioDto>>(resultados.AsReadOnly());
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<ResumenDiarioDto>>($"Error al generar resumen por rango: {ex.Message}");
        }
    }
}
