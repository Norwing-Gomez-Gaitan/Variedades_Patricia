using VariedadesPatricia.Domain.Enums;

namespace VariedadesPatricia.Application.DTOs.Venta;

public record VentaDto(
    int Id,
    string NumeroVenta,
    DateTime FechaVenta,
    decimal Subtotal,
    decimal Descuento,
    decimal Total,
    decimal MontoRecibido,
    decimal Cambio,
    EstadoVenta Estado,
    string EstadoDescripcion,
    int? ClienteId,
    string? ClienteNombre,
    int UsuarioId,
    string UsuarioNombre,
    string? Observaciones,
    IReadOnlyList<DetalleVentaDto> Detalles
);
