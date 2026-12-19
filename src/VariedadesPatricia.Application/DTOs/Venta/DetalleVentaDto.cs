namespace VariedadesPatricia.Application.DTOs.Venta;

public record DetalleVentaDto(
    int ProductoId,
    string ProductoNombre,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal
);
