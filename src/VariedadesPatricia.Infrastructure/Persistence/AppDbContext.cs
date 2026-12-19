using Microsoft.EntityFrameworkCore;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Infrastructure.Persistence.Configurations;

namespace VariedadesPatricia.Infrastructure.Persistence;

/// <summary>
/// Contexto principal de EF Core. Configura el WAL mode de SQLite al conectar,
/// protegiendo los datos ante cortes de electricidad.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar todas las configuraciones Fluent API del ensamblado
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <summary>
    /// Activa el modo WAL (Write-Ahead Logging) de SQLite.
    /// Debe llamarse una vez al iniciar la aplicación.
    /// </summary>
    public void ActivarWalMode()
    {
        Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
        Database.ExecuteSqlRaw("PRAGMA foreign_keys=ON;");
    }
}
