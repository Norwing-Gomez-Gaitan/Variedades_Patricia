using VariedadesPatricia.Domain.Entities;

namespace VariedadesPatricia.Domain.Interfaces;

public interface IProveedorRepository : IRepository<Proveedor>
{
    Task<IReadOnlyList<Proveedor>> BuscarPorNombreAsync(string termino, CancellationToken cancellationToken = default);
}
