using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VariedadesPatricia.Domain.Interfaces;
using VariedadesPatricia.Infrastructure.Persistence;

namespace VariedadesPatricia.Infrastructure.Repositories;

/// <summary>
/// Implementación genérica del patrón Repositorio.
/// Todas las implementaciones específicas heredan de esta clase.
/// </summary>
public class BaseRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

    public virtual async Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
        => await _dbSet.ToListAsync(cancellationToken);

    public virtual async Task<IReadOnlyList<T>> BuscarAsync(
        Expression<Func<T, bool>> predicado,
        CancellationToken cancellationToken = default)
        => await _dbSet.Where(predicado).ToListAsync(cancellationToken);

    public virtual async Task<bool> ExisteAsync(
        Expression<Func<T, bool>> predicado,
        CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(predicado, cancellationToken);

    public virtual async Task AgregarAsync(T entidad, CancellationToken cancellationToken = default)
        => await _dbSet.AddAsync(entidad, cancellationToken);

    public virtual void Actualizar(T entidad)
        => _dbSet.Update(entidad);

    public virtual void Eliminar(T entidad)
        => _dbSet.Remove(entidad);
}
