using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("Ventas");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.NumeroVenta)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(v => v.NumeroVenta).IsUnique();

        builder.Property(v => v.FechaVenta).IsRequired();

        builder.Property(v => v.Subtotal).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.Descuento).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.Total).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.MontoRecibido).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.Cambio).HasPrecision(18, 2).IsRequired();

        builder.Property(v => v.Estado).IsRequired();

        builder.Property(v => v.Observaciones).HasMaxLength(500);

        // Relaciones
        builder.HasOne(v => v.Cliente)
            .WithMany(c => c.Ventas)
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasOne(v => v.Usuario)
            .WithMany(u => u.Ventas)
            .HasForeignKey(v => v.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Detalles)
            .WithOne(d => d.Venta)
            .HasForeignKey(d => d.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
