using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Descripcion)
            .HasMaxLength(500);

        builder.Property(p => p.CodigoBarras)
            .HasMaxLength(100);

        builder.HasIndex(p => p.CodigoBarras)
            .IsUnique()
            .HasFilter("[CodigoBarras] IS NOT NULL");

        builder.Property(p => p.PrecioCompra)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PrecioVenta)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.StockActual)
            .IsRequired();

        builder.Property(p => p.StockMinimo)
            .IsRequired();

        builder.Property(p => p.Imagen)
            .HasMaxLength(500);

        builder.Property(p => p.Activo)
            .HasDefaultValue(true);

        // Relaciones
        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Proveedor)
            .WithMany(pr => pr.Productos)
            .HasForeignKey(p => p.ProveedorId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // Ignorar propiedades calculadas
        builder.Ignore(p => p.TieneStockBajo);
        builder.Ignore(p => p.SinStock);
    }
}
