using VariedadesPatricia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class ProductoImagenConfiguration : IEntityTypeConfiguration<ProductoImagen>
    {
        public void Configure(EntityTypeBuilder<ProductoImagen> builder)
        {
            builder.ToTable("ProductosImagenes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Ruta)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.EsPrincipal)
                .IsRequired();

            builder.Property(x => x.Orden)
                .IsRequired();

            builder.HasOne(x => x.Producto)
                .WithMany(x => x.Imagenes)
                .HasForeignKey(x => x.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new
            {
                x.ProductoId,
                x.Orden,
            }).IsUnique();
        }
    }
}
