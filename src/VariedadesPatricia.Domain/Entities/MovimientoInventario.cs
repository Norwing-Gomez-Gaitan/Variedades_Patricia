using VariedadesPatricia.Domain.Enums;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Registro de cada movimiento de inventario (entrada, salida, ajuste).
/// Permite trazar el historial completo del stock de un producto.
/// </summary>
public class MovimientoInventario : BaseEntity
{
    public TipoMovimiento Tipo { get; private set; }
    public int Cantidad { get; private set; }
    public int StockAnterior { get; private set; }
    public int StockResultante { get; private set; }
    public string? Motivo { get; private set; }
    public DateTime FechaMovimiento { get; private set; }

    // Claves foráneas
    public int ProductoId { get; private set; }
    public int UsuarioId { get; private set; }
    public int? VentaId { get; private set; }

    // Navegación
    public Producto Producto { get; private set; } = null!;
    public Usuario Usuario { get; private set; } = null!;
    public Venta? Venta { get; private set; }

    // Constructor privado para EF Core
    private MovimientoInventario() { }

    public static MovimientoInventario Crear(
        int productoId,
        int usuarioId,
        TipoMovimiento tipo,
        int cantidad,
        int stockAnterior,
        int stockResultante,
        string? motivo = null,
        int? ventaId = null)
    {
        return new MovimientoInventario
        {
            ProductoId = productoId,
            UsuarioId = usuarioId,
            Tipo = tipo,
            Cantidad = cantidad,
            StockAnterior = stockAnterior,
            StockResultante = stockResultante,
            Motivo = motivo,
            VentaId = ventaId,
            FechaMovimiento = DateTime.Now
        };
    }
}
