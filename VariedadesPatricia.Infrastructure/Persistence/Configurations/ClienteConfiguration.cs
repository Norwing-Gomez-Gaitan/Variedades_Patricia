using VariedadesPatricia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Identificacion)
                .HasMaxLength(50);

            builder.Property(x => x.Telefono1)
                .HasMaxLength(15);

            builder.Property(x => x.Telefono2)
                .HasMaxLength(15);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.Direccion)
                .HasMaxLength(300);

            builder.Property(x => x.Observaciones)
                .HasMaxLength(500);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.HasIndex(x => x.Nombre);

            builder.HasIndex(x => x.Telefono1);

            builder.HasIndex(x => x.Telefono2);

            builder.HasIndex(x => x.Email);

            builder.HasIndex(x => x.Identificacion)
                .IsUnique();

        }
    }
}
