using VariedadesPatricia.Domain.Common; 
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class DetalleCompra : BaseEntity
    {
        public int CompraId { get; private set; }
        public Compra Compra { get; private set; } = null!;
        public int ProductoId { get; private set; }
        public Producto Producto { get; private set; } = null!;
        public decimal Cantidad { get; private set; }
        public decimal PrecioUnitario { get; private set; }
        public decimal Subtotal { get; private set; } 

        private DetalleCompra()
        {
        }

        public DetalleCompra(
           int productoId,
           decimal cantidad,
           decimal precioUnitario)
        {
            ValidarDatos(
                productoId,
                cantidad,
                precioUnitario);

            ProductoId = productoId;

            Cantidad = cantidad;

            PrecioUnitario = precioUnitario;

            CalcularSubtotal();
        }

        public void Actualizar(
            int productoId,
            decimal cantidad,
            decimal precioUnitario)
        {
            if (productoId <= 0)
                throw new DomainException("El producto es obligatorio.");

            if (cantidad <= 0)
                throw new DomainException("La cantidad debe ser mayor que cero.");

            if (precioUnitario < 0)
                throw new DomainException("El precio unitario no puede ser negativo.");
            

            Cantidad = cantidad;

            PrecioUnitario = precioUnitario;

            CalcularSubtotal();
        }

        private void CalcularSubtotal() => Subtotal = Cantidad * PrecioUnitario;

        private static void ValidarDatos(
            int productoId,
            decimal cantidad,
            decimal precioUnitario)
        {
            if (productoId <= 0)
            {
                throw new DomainException(
                    "El producto es obligatorio.");
            }

            if (cantidad <= 0)
            {
                throw new DomainException(
                    "La cantidad debe ser mayor que cero.");
            }

            if (precioUnitario < 0)
            {
                throw new DomainException(
                    "El precio unitario no puede ser negativo.");
            }
        }


    }
}
