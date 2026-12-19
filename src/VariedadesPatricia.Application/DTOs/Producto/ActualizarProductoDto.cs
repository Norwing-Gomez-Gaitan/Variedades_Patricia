namespace VariedadesPatricia.Application.DTOs.Producto;

public record ActualizarProductoDto(
    int Id,
    string Nombre,
    string? Descripcion,
    string? CodigoBarras,
    decimal PrecioCompra,
    decimal PrecioVenta,
    int StockMinimo,
    int CategoriaId,
    int? ProveedorId
);
