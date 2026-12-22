
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class AtributoProductoConfiguration
        : IEntityTypeConfiguration<AtributoProducto>
    {
        public void Configure(
            EntityTypeBuilder<AtributoProducto> builder)
        {
            builder.ToTable("AtributosProducto");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.TipoDato)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.HasIndex(x => x.Nombre)
                .IsUnique();
        }
    }
}
