using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Producto;

namespace VariedadesPatricia.Application.Interfaces;

public interface IProductoService
{
    Task<Result<IReadOnlyList<ProductoDto>>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ProductoDto>> ObtenerPorCodigoBarrasAsync(string codigoBarras, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ProductoDto>>> BuscarAsync(string termino, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ProductoDto>>> ObtenerConStockBajoAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductoDto>> CrearAsync(CrearProductoDto dto, CancellationToken cancellationToken = default);
    Task<Result> ActualizarAsync(ActualizarProductoDto dto, CancellationToken cancellationToken = default);
    Task<Result> EliminarAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> AjustarStockAsync(int productoId, int cantidad, string motivo, int usuarioId, CancellationToken cancellationToken = default);
}
