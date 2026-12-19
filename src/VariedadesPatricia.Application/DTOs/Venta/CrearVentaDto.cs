namespace VariedadesPatricia.Application.DTOs.Venta;

/// <summary>
/// DTO de entrada para crear una nueva venta desde el POS.
/// </summary>
public record CrearVentaDto(
    int UsuarioId,
    int? ClienteId,
    decimal MontoRecibido,
    decimal Descuento,
    string? Observaciones,
    IReadOnlyList<ItemVentaDto> Items
);

/// <summary>
/// Representa un ítem del carrito en el punto de venta.
/// </summary>
public record ItemVentaDto(
    int ProductoId,
    int Cantidad
);
