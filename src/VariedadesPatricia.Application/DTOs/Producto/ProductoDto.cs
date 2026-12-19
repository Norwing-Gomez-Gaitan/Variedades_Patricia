namespace VariedadesPatricia.Application.DTOs.Producto;

public record ProductoDto(
    int Id,
    string Nombre,
    string? Descripcion,
    string? CodigoBarras,
    decimal PrecioCompra,
    decimal PrecioVenta,
    int StockActual,
    int StockMinimo,
    bool TieneStockBajo,
    bool SinStock,
    string? Imagen,
    int CategoriaId,
    string CategoriaNombre,
    int? ProveedorId,
    string? ProveedorNombre,
    bool Activo
);
