using VariedadesPatricia.Domain.Interfaces;
using VariedadesPatricia.Infrastructure.Persistence;

namespace VariedadesPatricia.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IProductoRepository Productos { get; }
    public IVentaRepository Ventas { get; }
    public IClienteRepository Clientes { get; }
    public ICategoriaRepository Categorias { get; }
    public IProveedorRepository Proveedores { get; }
    public IUsuarioRepository Usuarios { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Productos = new ProductoRepository(_context);
        Ventas = new VentaRepository(_context);
        Clientes = new ClienteRepository(_context);
        Categorias = new CategoriaRepository(_context);
        Proveedores = new ProveedorRepository(_context);
        Usuarios = new UsuarioRepository(_context);
    }

    public async Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
