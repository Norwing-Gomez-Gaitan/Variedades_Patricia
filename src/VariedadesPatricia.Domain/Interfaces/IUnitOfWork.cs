using VariedadesPatricia.Domain.Interfaces;

namespace VariedadesPatricia.Domain.Interfaces;

/// <summary>
/// Unidad de trabajo: agrupa todos los repositorios bajo una sola transacción.
/// Garantiza que las operaciones multi-entidad (ej: Venta + Stock) sean atómicas.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IProductoRepository Productos { get; }
    IVentaRepository Ventas { get; }
    IClienteRepository Clientes { get; }
    ICategoriaRepository Categorias { get; }
    IProveedorRepository Proveedores { get; }
    IUsuarioRepository Usuarios { get; }

    Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default);
}
