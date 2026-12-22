using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class MovimientoInventario: BaseEntity
    {
        public int ProductoId { get; private set; }
        public Producto Producto { get; private set; } = null!;
        public TipoMovimientoInventario Tipo {  get; private set; }
        public decimal Cantidad { get; private set; }
        public decimal StockAnterior { get; private set; }
        public decimal StockNuevo { get; private set; }
        public string? Motivo { get; private set; }
        public DateTime Fecha { get; private set; }

        private MovimientoInventario()
        {
        }

        public MovimientoInventario(
            int productoId,
            TipoMovimientoInventario tipo,
            decimal cantidad,
            decimal stockAnterior, 
            decimal stockNuevo,
            string? motivo = null)
        {
            ValidarDatos(
                productoId,
                cantidad,
                stockAnterior,
                stockNuevo,
                tipo);

            ProductoId = productoId;
            Tipo = tipo;
            Cantidad = cantidad;
            StockAnterior = stockAnterior;
            StockNuevo = stockNuevo;
            Motivo = motivo?.Trim();
            Fecha = DateTime.UtcNow;
        }

        private static void ValidarDatos(
            int productoId,
            decimal cantidad,
            decimal stockAnterior,
            decimal stockNuevo,
            TipoMovimientoInventario tipo
            )
        {
            if (productoId <= 0)
                throw new DomainException("El producto es obligatorio.");

            if (cantidad <= 0)
                throw new DomainException("La cantidad debe ser mayor que cero.");

            if (stockAnterior < 0)
                throw new DomainException("El stock anterior no puede ser negativo.");

            if(stockNuevo < 0)
                throw new DomainException("El stock nuevo no puede ser negativo.");

            switch (tipo)
            {
                case TipoMovimientoInventario.Entrada:
                    if(stockNuevo <= stockAnterior)
                        throw new DomainException(
                            "En una entrada de inventario el stock nuevo debe ser mayor que el stock anterior.");
                    break;

                case TipoMovimientoInventario.Salida:
                    if (stockNuevo >= stockAnterior)
                        throw new DomainException(
                            "En una salida de inventario el stock nuevo debe ser menor que el stock anterior.");
                    break;
            }
        }

    }
}
