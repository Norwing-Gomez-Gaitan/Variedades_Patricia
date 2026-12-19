using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Proveedor de productos para la tienda.
/// </summary>
public class Proveedor : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Contacto { get; private set; }
    public string? Telefono { get; private set; }
    public string? Direccion { get; private set; }
    public string? Observaciones { get; private set; }

    // Relación
    public ICollection<Producto> Productos { get; private set; } = new List<Producto>();

    // Constructor privado para EF Core
    private Proveedor() { }

    public static Proveedor Crear(
        string nombre,
        string? contacto = null,
        string? telefono = null,
        string? direccion = null,
        string? observaciones = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del proveedor no puede estar vacío.");

        return new Proveedor
        {
            Nombre = nombre.Trim(),
            Contacto = contacto?.Trim(),
            Telefono = telefono?.Trim(),
            Direccion = direccion?.Trim(),
            Observaciones = observaciones?.Trim()
        };
    }

    public void Actualizar(
        string nombre,
        string? contacto,
        string? telefono,
        string? direccion,
        string? observaciones)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del proveedor no puede estar vacío.");

        Nombre = nombre.Trim();
        Contacto = contacto?.Trim();
        Telefono = telefono?.Trim();
        Direccion = direccion?.Trim();
        Observaciones = observaciones?.Trim();
        FechaModificacion = DateTime.Now;
    }
}
