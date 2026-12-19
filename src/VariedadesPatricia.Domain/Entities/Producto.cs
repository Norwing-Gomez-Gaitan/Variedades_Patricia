using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities;

/// <summary>
/// Representa un producto del inventario de la tienda.
/// Encapsula todas las reglas de negocio relacionadas al producto (stock, precios, etc.).
/// </summary>
public class Producto : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string? CodigoBarras { get; private set; }
    public decimal PrecioCompra { get; private set; }
    public decimal PrecioVenta { get; private set; }
    public int StockActual { get; private set; }
    public int StockMinimo { get; private set; }
    public string? Imagen { get; private set; }

    // Claves foráneas
    public int CategoriaId { get; private set; }
    public int? ProveedorId { get; private set; }

    // Navegación
    public Categoria Categoria { get; private set; } = null!;
    public Proveedor? Proveedor { get; private set; }
    public ICollection<DetalleVenta> DetallesVenta { get; private set; } = new List<DetalleVenta>();
    public ICollection<MovimientoInventario> Movimientos { get; private set; } = new List<MovimientoInventario>();

    // Propiedad calculada
    public bool TieneStockBajo => StockActual <= StockMinimo;
    public bool SinStock => StockActual == 0;

    // Constructor privado para EF Core
    private Producto() { }

    public static Producto Crear(
        string nombre,
        decimal precioCompra,
        decimal precioVenta,
        int stockInicial,
        int stockMinimo,
        int categoriaId,
        string? descripcion = null,
        string? codigoBarras = null,
        int? proveedorId = null)
    {
        ValidarPrecios(precioCompra, precioVenta);
        ValidarStock(stockInicial, stockMinimo);

        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto no puede estar vacío.");

        return new Producto
        {
            Nombre = nombre.Trim(),
            Descripcion = descripcion?.Trim(),
            CodigoBarras = codigoBarras?.Trim(),
            PrecioCompra = precioCompra,
            PrecioVenta = precioVenta,
            StockActual = stockInicial,
            StockMinimo = stockMinimo,
            CategoriaId = categoriaId,
            ProveedorId = proveedorId
        };
    }

    public void Actualizar(
        string nombre,
        decimal precioCompra,
        decimal precioVenta,
        int stockMinimo,
        int categoriaId,
        string? descripcion,
        string? codigoBarras,
        int? proveedorId)
    {
        ValidarPrecios(precioCompra, precioVenta);
        ValidarStock(StockActual, stockMinimo);

        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto no puede estar vacío.");

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim();
        CodigoBarras = codigoBarras?.Trim();
        PrecioCompra = precioCompra;
        PrecioVenta = precioVenta;
        StockMinimo = stockMinimo;
        CategoriaId = categoriaId;
        ProveedorId = proveedorId;
        FechaModificacion = DateTime.Now;
    }

    /// <summary>
    /// Reduce el stock al realizar una venta. Lanza excepción si no hay suficiente.
    /// </summary>
    public void ReducirStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad a reducir debe ser mayor a cero.");

        if (StockActual < cantidad)
            throw new ProductoSinStockException(Nombre, StockActual, cantidad);

        StockActual -= cantidad;
        FechaModificacion = DateTime.Now;
    }

    /// <summary>
    /// Aumenta el stock al registrar una entrada de inventario.
    /// </summary>
    public void AumentarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad a aumentar debe ser mayor a cero.");

        StockActual += cantidad;
        FechaModificacion = DateTime.Now;
    }

    public void ActualizarImagen(string? rutaImagen)
    {
        Imagen = rutaImagen;
        FechaModificacion = DateTime.Now;
    }

    private static void ValidarPrecios(decimal precioCompra, decimal precioVenta)
    {
        if (precioCompra < 0)
            throw new DomainException("El precio de compra no puede ser negativo.");
        if (precioVenta <= 0)
            throw new DomainException("El precio de venta debe ser mayor a cero.");
    }

    private static void ValidarStock(int stockActual, int stockMinimo)
    {
        if (stockActual < 0)
            throw new DomainException("El stock no puede ser negativo.");
        if (stockMinimo < 0)
            throw new DomainException("El stock mínimo no puede ser negativo.");
    }
}
