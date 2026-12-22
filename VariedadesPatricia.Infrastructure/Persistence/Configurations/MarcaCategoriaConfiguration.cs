using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class MarcaCategoriaConfiguration : IEntityTypeConfiguration<MarcaCategoria>
    {
        public void Configure(EntityTypeBuilder<MarcaCategoria> builder)
        {
            builder.ToTable("MarcaCategorias");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Marca)
               .WithMany(x => x.MarcasCategorias)
               .HasForeignKey(x => x.MarcaId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Categoria)
                .WithMany(x => x.MarcasCategorias)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SubCategoria)
                .WithMany()
                .HasForeignKey(x => x.SubCategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.MarcaId,
                x.CategoriaId,
                x.SubCategoriaId
            }).IsUnique();
        }
    }
}
