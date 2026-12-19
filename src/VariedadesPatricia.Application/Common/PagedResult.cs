namespace VariedadesPatricia.Application.Common;

/// <summary>
/// Resultado paginado para listados con muchos registros.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = new List<T>();
    public int TotalRegistros { get; init; }
    public int PaginaActual { get; init; }
    public int TamanoPagina { get; init; }
    public int TotalPaginas => (int)Math.Ceiling((double)TotalRegistros / TamanoPagina);
    public bool TienePaginaAnterior => PaginaActual > 1;
    public bool TienePaginaSiguiente => PaginaActual < TotalPaginas;

    public static PagedResult<T> Crear(IReadOnlyList<T> items, int totalRegistros, int paginaActual, int tamanoPagina)
        => new()
        {
            Items = items,
            TotalRegistros = totalRegistros,
            PaginaActual = paginaActual,
            TamanoPagina = tamanoPagina
        };
}
