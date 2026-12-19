using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<bool> TieneProductosAsync(int categoriaId, CancellationToken cancellationToken = default);
}
