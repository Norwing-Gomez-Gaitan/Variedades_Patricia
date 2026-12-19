namespace VariedadesPatricia.Application.DTOs.Reporte;

/// <summary>
/// Resumen de operaciones del día para el dashboard y reportes diarios.
/// </summary>
public record ResumenDiarioDto(
    DateTime Fecha,
    int TotalVentas,
    decimal TotalIngresos,
    decimal TotalDescuentos,
    int ProductosVendidos,
    decimal TicketPromedio,
    IReadOnlyList<ProductoMasVendidoDto> TopProductos
);

public record ProductoMasVendidoDto(
    int ProductoId,
    string Nombre,
    int CantidadVendida,
    decimal TotalGenerado
);
