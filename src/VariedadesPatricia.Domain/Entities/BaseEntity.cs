namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Clase base para todas las entidades del dominio.
/// Provee un identificador entero autoincrementable y metadatos de auditoría.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime? FechaModificacion { get; set; }
    public bool Activo { get; set; } = true;
}
