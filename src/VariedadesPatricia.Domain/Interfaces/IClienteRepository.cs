using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Domain.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<IReadOnlyList<Cliente>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default);
}
