using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Pago: BaseEntity
    {
        public int VentaId { get; private set; }
        public Venta Venta { get; private set; } = null!;
        public decimal Monto { get; private set; }
        public Moneda Moneda { get; private set; }
        public TipoPago Tipo { get; private set; }
        public decimal TasaCambio { get; private set; }
        public decimal MontoEnCordobas { get; private set; }

        private Pago()
        {
        }   

        public Pago(
            decimal monto,
            Moneda moneda,
            TipoPago tipo,
            decimal tasaCambio)
        {
            if (monto <= 0)
            {
                throw new DomainException("El monto del pago debe ser mayor que cero.");
            }

            if (tasaCambio <= 0)
            {
                throw new DomainException("La tasa de cambio debe ser mayor que cero.");
            }

            Monto = monto;

            Moneda = moneda;

            Tipo = tipo;

            TasaCambio = tasaCambio;

            MontoEnCordobas = moneda == Moneda.Cordoba
                ? monto
                : monto * tasaCambio;
        }

    }
}
