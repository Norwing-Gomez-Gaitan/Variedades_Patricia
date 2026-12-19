using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Venta;

namespace VariedadesPatricia.Application.Interfaces;

public interface IVentaService
{
    Task<Result<VentaDto>> RegistrarVentaAsync(CrearVentaDto dto, CancellationToken cancellationToken = default);
    Task<Result<VentaDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<VentaDto>>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default);
    Task<Result> AnularVentaAsync(int id, string motivo, CancellationToken cancellationToken = default);
}
