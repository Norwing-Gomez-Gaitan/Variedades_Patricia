namespace VariedadesPatricia.Application.DTOs.Producto;

public record CrearProductoDto(
    string Nombre,
    string? Descripcion,
    string? CodigoBarras,
    decimal PrecioCompra,
    decimal PrecioVenta,
    int StockInicial,
    int StockMinimo,
    int CategoriaId,
    int? ProveedorId
);
