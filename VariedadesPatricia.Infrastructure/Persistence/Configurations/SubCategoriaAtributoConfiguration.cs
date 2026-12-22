
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class SubCategoriaAtributoConfiguration
        : IEntityTypeConfiguration<SubCategoriaAtributo>
    {
        public void Configure(
            EntityTypeBuilder<SubCategoriaAtributo> builder)
        {
            builder.ToTable("SubCategoriasAtributos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.EsObligatorio)
                .IsRequired();

            builder.Property(x => x.Orden)
                .IsRequired();

            builder.HasOne(x => x.SubCategoria)
                .WithMany(x => x.Atributos)
                .HasForeignKey(x => x.SubCategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AtributoProducto)
                .WithMany(x => x.SubCategorias)
                .HasForeignKey(x => x.AtributoProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.SubCategoriaId,
                x.AtributoProductoId
            }).IsUnique();
        }
    }
}
