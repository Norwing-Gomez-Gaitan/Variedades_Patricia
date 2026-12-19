using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Domain.Interfaces;

/// <summary>
/// Contrato del repositorio de ventas con consultas especializadas para reportes.
/// </summary>
public interface IVentaRepository : IRepository<Venta>
{
    Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Venta>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Venta>> ObtenerPorClienteAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<string> GenerarNumeroVentaAsync(CancellationToken cancellationToken = default);
    Task<decimal> ObtenerTotalVentasDiaAsync(DateTime fecha, CancellationToken cancellationToken = default);
}
