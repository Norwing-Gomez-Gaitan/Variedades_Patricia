using Microsoft.EntityFrameworkCore;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Domain.Interfaces;
using VariedadesPatricia.Infrastructure.Persistence;

namespace VariedadesPatricia.Infrastructure.Repositories;

public class VentaRepository : BaseRepository<Venta>, IVentaRepository
{
    public VentaRepository(AppDbContext context) : base(context) { }

    public async Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Ventas
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .Include(v => v.Usuario)
            .Include(v => v.Cliente)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Venta>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default)
        => await _context.Ventas
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .Where(v => v.FechaVenta >= desde && v.FechaVenta <= hasta && v.Activo)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Venta>> ObtenerPorClienteAsync(int clienteId, CancellationToken cancellationToken = default)
        => await _context.Ventas
            .Include(v => v.Detalles)
            .Where(v => v.ClienteId == clienteId && v.Activo)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync(cancellationToken);

    public async Task<string> GenerarNumeroVentaAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.Now.Year;
        var totalVentas = await _context.Ventas.CountAsync(v => v.FechaVenta.Year == year, cancellationToken);
        return $"VEN-{year}-{(totalVentas + 1).ToString("D6")}";
    }

    public async Task<decimal> ObtenerTotalVentasDiaAsync(DateTime fecha, CancellationToken cancellationToken = default)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1).AddTicks(-1);
        
        return await _context.Ventas
            .Where(v => v.FechaVenta >= inicio && v.FechaVenta <= fin && v.Estado == Domain.Enums.EstadoVenta.Completada && v.Activo)
            .SumAsync(v => v.Total, cancellationToken);
    }
}

public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
{
    public ClienteRepository(AppDbContext context) : base(context) { }
    
    public async Task<IReadOnlyList<Cliente>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default)
        => await _context.Clientes
            .Where(c => (c.Nombre.Contains(termino) || (c.Apellido != null && c.Apellido.Contains(termino))) && c.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync(cancellationToken);
}

public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context) { }
    
    public async Task<bool> TieneProductosAsync(int categoriaId, CancellationToken cancellationToken = default)
        => await _context.Productos.AnyAsync(p => p.CategoriaId == categoriaId && p.Activo, cancellationToken);
}

public class ProveedorRepository : BaseRepository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(AppDbContext context) : base(context) { }
    
    public async Task<IReadOnlyList<Proveedor>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default)
        => await _context.Proveedores
            .Where(p => p.Nombre.Contains(termino) && p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);
}

public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context) { }
    
    public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
        => await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == nombreUsuario.ToLower() && u.Activo, cancellationToken);
}
