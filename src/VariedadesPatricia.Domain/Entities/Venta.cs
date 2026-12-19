using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Venta realizada en el punto de venta. Agrupa los detalles y calcula totales.
/// </summary>
public class Venta : BaseEntity
{
    public string NumeroVenta { get; private set; } = string.Empty;
    public DateTime FechaVenta { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal Total { get; private set; }
    public decimal MontoRecibido { get; private set; }
    public decimal Cambio { get; private set; }
    public EstadoVenta Estado { get; private set; }
    public string? Observaciones { get; private set; }

    // Claves foráneas
    public int? ClienteId { get; private set; }
    public int UsuarioId { get; private set; }

    // Navegación
    public Cliente? Cliente { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
    public ICollection<DetalleVenta> Detalles { get; private set; } = new List<DetalleVenta>();

    // Constructor privado para EF Core
    private Venta() { }

    /// <summary>
    /// Crea una nueva venta. Los detalles se agregan después con AgregarDetalle().
    /// </summary>
    public static Venta Crear(
        string numeroVenta,
        int usuarioId,
        int? clienteId = null,
        string? observaciones = null)
    {
        if (string.IsNullOrWhiteSpace(numeroVenta))
            throw new DomainException("El número de venta no puede estar vacío.");

        return new Venta
        {
            NumeroVenta = numeroVenta.Trim(),
            FechaVenta = DateTime.Now,
            UsuarioId = usuarioId,
            ClienteId = clienteId,
            Observaciones = observaciones,
            Estado = EstadoVenta.Pendiente
        };
    }

    /// <summary>
    /// Confirma la venta aplicando descuento y registrando el monto recibido.
    /// </summary>
    public void Confirmar(decimal montoRecibido, decimal descuento = 0)
    {
        if (Estado != EstadoVenta.Pendiente)
            throw new VentaInvalidaException("Solo se pueden confirmar ventas en estado Pendiente.");

        if (!Detalles.Any())
            throw new VentaInvalidaException("No se puede confirmar una venta sin productos.");

        if (descuento < 0 || descuento > Subtotal)
            throw new DomainException("El descuento no puede ser negativo ni mayor al subtotal.");

        Descuento = descuento;
        Total = Subtotal - Descuento;

        if (montoRecibido < Total)
            throw new VentaInvalidaException($"El monto recibido ({montoRecibido:C}) es insuficiente. Total: {Total:C}");

        MontoRecibido = montoRecibido;
        Cambio = MontoRecibido - Total;
        Estado = EstadoVenta.Completada;
        FechaModificacion = DateTime.Now;
    }

    /// <summary>
    /// Anula la venta. Solo se pueden anular ventas Completadas.
    /// </summary>
    public void Anular(string motivo)
    {
        if (Estado == EstadoVenta.Anulada)
            throw new VentaInvalidaException("La venta ya se encuentra anulada.");

        Estado = EstadoVenta.Anulada;
        Observaciones = $"[ANULADA: {motivo}] {Observaciones}".Trim();
        FechaModificacion = DateTime.Now;
    }

    /// <summary>
    /// Agrega un detalle (línea de producto) a la venta y recalcula el subtotal.
    /// </summary>
    internal void AgregarDetalle(DetalleVenta detalle)
    {
        if (Estado != EstadoVenta.Pendiente)
            throw new VentaInvalidaException("No se pueden agregar productos a una venta que no está Pendiente.");

        ((List<DetalleVenta>)Detalles).Add(detalle);
        RecalcularSubtotal();
    }

    private void RecalcularSubtotal()
    {
        Subtotal = Detalles.Sum(d => d.Subtotal);
    }
}
