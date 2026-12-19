using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Usuario del sistema. Controla el acceso por roles.
/// </summary>
public class Usuario : BaseEntity
{
    public string NombreUsuario { get; private set; } = string.Empty;
    public string NombreCompleto { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public RolUsuario Rol { get; private set; }
    public DateTime? UltimoAcceso { get; private set; }

    // Relaciones
    public ICollection<Venta> Ventas { get; private set; } = new List<Venta>();
    public ICollection<MovimientoInventario> Movimientos { get; private set; } = new List<MovimientoInventario>();

    // Constructor privado para EF Core
    private Usuario() { }

    public static Usuario Crear(
        string nombreUsuario,
        string nombreCompleto,
        string passwordHash,
        RolUsuario rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new DomainException("El nombre de usuario no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new DomainException("El nombre completo no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("El password hash no puede estar vacío.");

        return new Usuario
        {
            NombreUsuario = nombreUsuario.Trim().ToLower(),
            NombreCompleto = nombreCompleto.Trim(),
            PasswordHash = passwordHash,
            Rol = rol
        };
    }

    public void RegistrarAcceso()
    {
        UltimoAcceso = DateTime.Now;
    }

    public void CambiarPassword(string nuevoHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoHash))
            throw new DomainException("El nuevo password hash no puede estar vacío.");

        PasswordHash = nuevoHash;
        FechaModificacion = DateTime.Now;
    }

    public void CambiarRol(RolUsuario nuevoRol)
    {
        Rol = nuevoRol;
        FechaModificacion = DateTime.Now;
    }

    public bool EsAdministrador => Rol == RolUsuario.Administrador;
}
