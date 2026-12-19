using Microsoft.EntityFrameworkCore;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Domain.Interfaces;
using VariedadesPatricia.Infrastructure.Persistence;

namespace VariedadesPatricia.Infrastructure.Repositories;

public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
{
    public ProductoRepository(AppDbContext context) : base(context) { }

    public async Task<Producto?> ObtenerPorCodigoBarrasAsync(string codigoBarras, CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .FirstOrDefaultAsync(p => p.CodigoBarras == codigoBarras, cancellationToken);

    public async Task<IReadOnlyList<Producto>> ObtenerConStockBajoAsync(CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.StockActual <= p.StockMinimo && p.Activo)
            .OrderBy(p => p.StockActual)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Producto>> ObtenerPorCategoriaAsync(int categoriaId, CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.CategoriaId == categoriaId && p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Producto>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Where(p => p.Nombre.Contains(termino) && p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

    public async Task<Producto?> ObtenerConDetallesAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public override async Task<IReadOnlyList<Producto>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
        => await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);
}
