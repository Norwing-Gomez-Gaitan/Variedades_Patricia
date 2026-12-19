using System.Linq.Expressions;

namespace VariedadesPatricia.Domain.Interfaces;

/// <summary>
/// Contrato genérico de repositorio. Define las operaciones CRUD básicas.
/// Todas las entidades del sistema tienen acceso a estas operaciones.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> BuscarAsync(Expression<Func<T, bool>> predicado, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> predicado, CancellationToken cancellationToken = default);
    Task AgregarAsync(T entidad, CancellationToken cancellationToken = default);
    void Actualizar(T entidad);
    void Eliminar(T entidad);
}
