using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Domain.Interfaces;

/// <summary>
/// Contrato específico del repositorio de productos.
/// Extiende el repositorio genérico con consultas propias del negocio.
/// </summary>
public interface IProductoRepository : IRepository<Producto>
{
    Task<Producto?> ObtenerPorCodigoBarrasAsync(string codigoBarras, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Producto>> ObtenerConStockBajoAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Producto>> ObtenerPorCategoriaAsync(int categoriaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Producto>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default);
    Task<Producto?> ObtenerConDetallesAsync(int id, CancellationToken cancellationToken = default);
}
