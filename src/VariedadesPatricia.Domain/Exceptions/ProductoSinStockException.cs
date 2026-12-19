namespace VariedadesPatricia.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta vender un producto sin stock suficiente.
/// </summary>
public class ProductoSinStockException : DomainException
{
    public string NombreProducto { get; }
    public int StockDisponible { get; }
    public int CantidadSolicitada { get; }

    public ProductoSinStockException(string nombreProducto, int stockDisponible, int cantidadSolicitada)
        : base($"Stock insuficiente para '{nombreProducto}'. Disponible: {stockDisponible}, Solicitado: {cantidadSolicitada}.")
    {
        NombreProducto = nombreProducto;
        StockDisponible = stockDisponible;
        CantidadSolicitada = cantidadSolicitada;
    }
}
