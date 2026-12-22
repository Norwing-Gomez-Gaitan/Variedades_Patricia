using Microsoft.EntityFrameworkCore;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<SubCategoria> SubCategorias => Set<SubCategoria>();

        public DbSet<Marca> Marcas => Set<Marca>();
        public DbSet<MarcaCategoria> MarcaCategorias => Set<MarcaCategoria>();

        public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();

        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<ProductoImagen> ProductosImagenes => Set <ProductoImagen>();

        public DbSet<AtributoProducto> AtributosProducto => Set<AtributoProducto>();
        public DbSet<ProductoAtributo> ProductosAtributos => Set<ProductoAtributo>();
        public DbSet<SubCategoriaAtributo> SubCategoriasAtributos => Set<SubCategoriaAtributo>();

        public DbSet<Proveedor> Proveedores => Set<Proveedor>();

        public DbSet<Compra> Compras => Set<Compra>();
        public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();

        public DbSet<Cliente> Clientes => Set<Cliente>();

        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

        public DbSet<Pago> Pagos => Set<Pago>();

        public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

        public DbSet<ConfiguracionTienda> ConfiguracionesTienda
            => Set<ConfiguracionTienda>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
