using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Reporte;

namespace VariedadesPatricia.Application.Interfaces;

public interface IReporteService
{
    Task<Result<ResumenDiarioDto>> ObtenerResumenDiarioAsync(DateTime fecha, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ResumenDiarioDto>>> ObtenerResumenPorRangoAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default);
}
