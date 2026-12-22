using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Compra: AuditableEntity
    {
        public int ProveedorId { get; private set; }
        public Proveedor Proveedor { get; private set; } = null!;
        public DateTime Fecha { get; private set; }
        public EstadoCompra Estado { get; private set; }
        public decimal Total { get; private set; }
        public ICollection<DetalleCompra> Detalles { get; private set; }
        = new List<DetalleCompra>();

        private Compra()
        {
        }

        public Compra(int proveedorId, DateTime fecha)
        {
            if (proveedorId <= 0)
                throw new DomainException("El proveedor es obligatorio.");

            ProveedorId = proveedorId;
            Fecha = fecha;
            Estado = EstadoCompra.Pendiente;
        }

        public void AgregarDetalle(DetalleCompra detalle)
        {
            if (Estado != EstadoCompra.Pendiente)
                throw new DomainException(
                    "No se pueden agregar detalles a una compra que no está pendiente.");

            if (detalle is null)
                throw new DomainException("El detalle de compra es obligatorio.");

            Detalles.Add(detalle);

            RecalcularTotal();
        }

        public void EliminarDetalle(DetalleCompra detalle)
        {
            if (Estado != EstadoCompra.Pendiente)
            {
                throw new DomainException(
                    "No se pueden eliminar detalles de una compra que no está pendiente.");
            }

            if (!Detalles.Remove(detalle))
            {
                throw new DomainException(
                    "El detalle no pertenece a esta compra.");
            }

            RecalcularTotal();
        }

        public void MarcarComoRecibida()
        {
            if (Estado != EstadoCompra.Pendiente)
            {
                throw new DomainException(
                    "Solo una compra pendiente puede marcarse como recibida.");
            }

            if (!Detalles.Any())
            {
                throw new DomainException("La compra debe tener al menos un detalle.");
            }

            Estado = EstadoCompra.Recibida;
        }

        public void Cancelar()
        {
            if (Estado != EstadoCompra.Pendiente)
            {
                throw new DomainException("Solo una compra pendiente puede cancelarse.");
            }

            Estado = EstadoCompra.Cancelada;
        }

        private void RecalcularTotal() => Total = Detalles.Sum(x => x.Subtotal);

    }
}
