using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VariedadesPatricia.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // Cadena de conexión estática solo para propósitos de diseño/migración
        optionsBuilder.UseSqlite("Data Source=VariedadesPatricia.db");

        return new AppDbContext(optionsBuilder.Options);
    }
}
