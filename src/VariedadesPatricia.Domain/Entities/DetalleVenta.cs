using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Línea de detalle de una venta. Representa un producto con su cantidad y precio en el momento de la venta.
/// </summary>
public class DetalleVenta : BaseEntity
{
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal Subtotal { get; private set; }

    // Claves foráneas
    public int VentaId { get; private set; }
    public int ProductoId { get; private set; }

    // Navegación
    public Venta Venta { get; private set; } = null!;
    public Producto Producto { get; private set; } = null!;

    // Constructor privado para EF Core
    private DetalleVenta() { }

    /// <summary>
    /// Crea un detalle de venta y lo asocia a la venta padre.
    /// Inmediatamente reduce el stock del producto.
    /// </summary>
    public static DetalleVenta Crear(Venta venta, Producto producto, int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        // Reducir stock en el dominio (regla de negocio central)
        producto.ReducirStock(cantidad);

        var detalle = new DetalleVenta
        {
            VentaId = venta.Id,
            ProductoId = producto.Id,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.PrecioVenta,
            Subtotal = producto.PrecioVenta * cantidad
        };

        // Notificar a la venta para que recalcule el subtotal
        venta.AgregarDetalle(detalle);

        return detalle;
    }
}
