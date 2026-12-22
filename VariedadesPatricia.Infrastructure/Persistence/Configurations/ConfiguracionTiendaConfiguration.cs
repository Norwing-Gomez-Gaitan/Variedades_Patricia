using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Infrastructure.Persistence.Configurations
{
    public class ConfiguracionTiendaConfiguration
        : IEntityTypeConfiguration<ConfiguracionTienda>
    {
        public void Configure(
             EntityTypeBuilder<ConfiguracionTienda> builder)
        {
            builder.ToTable("ConfiguracionesTienda");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NombreTienda)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.RazonSocial)
                .HasMaxLength(200);

            builder.Property(c => c.Direccion)
                .HasMaxLength(300);

            builder.Property(c => c.Telefono1)
                .HasMaxLength(10);

            builder.Property(c => c.Telefono2)
                .HasMaxLength(10);

            builder.Property(c => c.CorreoElectronico)
                .HasMaxLength(50);

            builder.Property(c => c.MonedaPredeterminada)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.UpdatedAt)
                .IsRequired(false);

        }
    }
}
