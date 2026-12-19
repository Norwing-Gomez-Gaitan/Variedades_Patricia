using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Descripcion).HasMaxLength(300);
        builder.HasIndex(c => c.Nombre).IsUnique();
    }
}

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Apellido).HasMaxLength(150);
        builder.Property(c => c.Telefono).HasMaxLength(20);
        builder.Property(c => c.Direccion).HasMaxLength(300);
        builder.Property(c => c.Observaciones).HasMaxLength(500);
        builder.Ignore(c => c.NombreCompleto);
    }
}

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("Proveedores");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Contacto).HasMaxLength(150);
        builder.Property(p => p.Telefono).HasMaxLength(20);
        builder.Property(p => p.Direccion).HasMaxLength(300);
        builder.Property(p => p.Observaciones).HasMaxLength(500);
    }
}

public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("DetallesVenta");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Cantidad).IsRequired();
        builder.Property(d => d.PrecioUnitario).HasPrecision(18, 2).IsRequired();
        builder.Property(d => d.Subtotal).HasPrecision(18, 2).IsRequired();

        builder.HasOne(d => d.Producto)
            .WithMany(p => p.DetallesVenta)
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MovimientoInventarioConfiguration : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("MovimientosInventario");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Tipo).IsRequired();
        builder.Property(m => m.Cantidad).IsRequired();
        builder.Property(m => m.Motivo).HasMaxLength(300);

        builder.HasOne(m => m.Producto)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Usuario)
            .WithMany(u => u.Movimientos)
            .HasForeignKey(m => m.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.NombreUsuario).IsRequired().HasMaxLength(50);
        builder.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(200);
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.Rol).IsRequired();
        builder.HasIndex(u => u.NombreUsuario).IsUnique();
        builder.Ignore(u => u.EsAdministrador);
    }
}
