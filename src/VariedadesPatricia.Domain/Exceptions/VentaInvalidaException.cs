namespace VariedadesPatricia.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta realizar una operación inválida sobre una venta.
/// </summary>
public class VentaInvalidaException : DomainException
{
    public VentaInvalidaException(string message) : base(message) { }
}
