using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Venta: AuditableEntity
    {
        public int? ClienteId { get; private set; }
        public Cliente? Cliente { get; private set; }
        public DateTime Fecha { get; private set; }
        public EstadoVenta Estado { get; private set; }
        public decimal Total { get; private set; }
        public ICollection<DetalleVenta> Detalles 
            = new List<DetalleVenta>();
        public ICollection<Pago> Pagos { get; private set; } 
        = new List<Pago>();

        private Venta()
        {
        }

        public Venta(DateTime fecha, int? clienteId = null)
        {
            if (clienteId.HasValue && clienteId.Value <= 0)
                throw new DomainException("El cliente no es válido.");

            Fecha = fecha; 
            ClienteId = clienteId;
            Estado = EstadoVenta.Pendiente;
        }

        public void AgregarDetalle(DetalleVenta detalle)
        {
            if(Estado != EstadoVenta.Pendiente)
                throw new DomainException(
                    "No se pueden agregar detalles a una venta que no está pendiente.");

            if (detalle is null)
                throw new DomainException("El detalle de venta es obligatorio.");

            Detalles.Add(detalle);

            RecalcularTotal();
        }

        public void EliminarDetalle(DetalleVenta detalle)
        {
            if (Estado != EstadoVenta.Pendiente)
                throw new DomainException(
                    "No se pueden eliminar detalles de una venta que no está pendiente.");

            if(!Detalles.Remove(detalle))
                throw new DomainException("El detalle no pertenece a esta venta.");

            RecalcularTotal();
        }

        public void AgregarPago(Pago pago)
        {
            if (Estado != EstadoVenta.Pendiente)
            {
                throw new DomainException(
                    "No se pueden agregar pagos a una venta que no está pendiente.");
            }

            if (pago is null)
            {
                throw new DomainException("El pago es obligatorio.");
            }

            Pagos.Add(pago);
        }

        public void Completar()
        {
            if(Estado != EstadoVenta.Pendiente)
                throw new DomainException("La venta no está pendiente.");

            if(!Detalles.Any())
                throw new DomainException("La venta debe tener al menos un producto.");

            if (!Pagos.Any())
                throw new DomainException("La venta debe tener al menos un pago.");

            decimal totalPagado = Pagos.Sum(x => x.MontoEnCordobas);

            if (totalPagado < Total)
                throw new DomainException("El monto pagado no cubre el total de la venta.");

            Estado = EstadoVenta.Completada;
        }

        public void Cancelar()
        {
            if(Estado != EstadoVenta.Pendiente)
                throw new DomainException("Solo una venta pendiente puede cancelarse.");

            Estado = EstadoVenta.Cancelada;
        }

        private void RecalcularTotal() => Total = Detalles.Sum(x => x.Subtotal);

    }
}
