using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class ProductoAtributoConfiguration 
        : IEntityTypeConfiguration<ProductoAtributo>
    {
        public void Configure(EntityTypeBuilder<ProductoAtributo> builder)
        {
            builder.ToTable("ProductosAtributos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Valor)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasOne(x => x.Producto)
                .WithMany(x => x.Atributos)
                .HasForeignKey(x => x.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AtributoProducto)
                .WithMany(x => x.Productos)
                .HasForeignKey(x => x.AtributoProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.ProductoId,
                x.AtributoProductoId
            }).IsUnique();
        }
    }
}
