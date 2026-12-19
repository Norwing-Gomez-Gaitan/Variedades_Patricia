namespace VariedadesPatricia.Domain.Exceptions;

/// <summary>
/// Excepción base para todas las violaciones de reglas de negocio del dominio.
/// Permite que la capa de aplicación las capture y las convierta en Result<T> con mensajes legibles.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}
