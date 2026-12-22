using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.ToTable("Productos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.CodigoBarra)
                .HasMaxLength(50);

            builder.Property(x => x.Modelo)
                .HasMaxLength(100);

            builder.Property(x => x.MesesGarantia)
                .IsRequired();

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.Property(x => x.PrecioCompra)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.PrecioVenta)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.Stock)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.StockMinimo)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.Observaciones)
                .HasMaxLength(500);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.HasOne(x => x.Categoria)
                .WithMany()
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SubCategoria)
                .WithMany(x => x.Productos)
                .HasForeignKey(x => x.SubCategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Marca)
                .WithMany(x => x.Productos)
                .HasForeignKey(x => x.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UnidadMedida)
                .WithMany(x => x.Productos)
                .HasForeignKey(x => x.UnidadMedidaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Codigo)
                 .IsUnique();

            builder.HasIndex(x => x.CodigoBarra);

            builder.HasIndex(x => x.Nombre);

            builder.HasIndex(x => x.CategoriaId);

            builder.HasIndex(x => x.MarcaId);

            builder.HasIndex(x => x.SubCategoriaId);

            builder.HasIndex(x => x.UnidadMedidaId);

            builder.HasIndex(x => x.IsActive);

            builder.HasIndex(x => new
            {
                x.MarcaId,
                x.SubCategoriaId
            });

        }
    }
}
