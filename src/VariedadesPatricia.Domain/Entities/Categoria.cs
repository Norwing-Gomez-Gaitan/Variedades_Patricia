using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Categoría a la que pertenece un producto.
/// </summary>
public class Categoria : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }

    // Relación
    public ICollection<Producto> Productos { get; private set; } = new List<Producto>();

    // Constructor privado para EF Core
    private Categoria() { }

    public static Categoria Crear(string nombre, string? descripcion = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la categoría no puede estar vacío.");

        return new Categoria
        {
            Nombre = nombre.Trim(),
            Descripcion = descripcion?.Trim()
        };
    }

    public void Actualizar(string nombre, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la categoría no puede estar vacío.");

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim();
        FechaModificacion = DateTime.Now;
    }
}
