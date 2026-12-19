using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Cliente registrado en el sistema. Permite llevar historial de compras.
/// </summary>
public class Cliente : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Apellido { get; private set; }
    public string? Telefono { get; private set; }
    public string? Direccion { get; private set; }
    public string? Observaciones { get; private set; }

    // Relación
    public ICollection<Venta> Ventas { get; private set; } = new List<Venta>();

    // Propiedad calculada
    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    // Constructor privado para EF Core
    private Cliente() { }

    public static Cliente Crear(
        string nombre,
        string? apellido = null,
        string? telefono = null,
        string? direccion = null,
        string? observaciones = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del cliente no puede estar vacío.");

        return new Cliente
        {
            Nombre = nombre.Trim(),
            Apellido = apellido?.Trim(),
            Telefono = telefono?.Trim(),
            Direccion = direccion?.Trim(),
            Observaciones = observaciones?.Trim()
        };
    }

    public void Actualizar(
        string nombre,
        string? apellido,
        string? telefono,
        string? direccion,
        string? observaciones)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del cliente no puede estar vacío.");

        Nombre = nombre.Trim();
        Apellido = apellido?.Trim();
        Telefono = telefono?.Trim();
        Direccion = direccion?.Trim();
        Observaciones = observaciones?.Trim();
        FechaModificacion = DateTime.Now;
    }
}
