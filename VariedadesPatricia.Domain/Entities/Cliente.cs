
using System.Security.Cryptography.X509Certificates;
using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Cliente: ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public string? Identificacion { get; private set; }
        public string? Telefono1 { get; private set; }
        public string? Telefono2 { get; private set; }
        public string? Email { get; private set; }
        public string? Direccion { get; private set; }
        public string? Observaciones { get; private set; }
        public ICollection<Venta> Ventas { get; private set; }
        = new List<Venta>();

        private Cliente()
        {
        }

        public Cliente(
            string nombre,
            string? identificacion = null,
            string? telefono1 = null,
            string? telefono2 = null,
            string? email = null,
            string? direccion = null,
            string? observaciones = null)
        {
            SetData(
                nombre,
                identificacion,
                telefono1,
                telefono2,
                email,
                direccion,
                observaciones);
        }

        public void Actualizar(
            string nombre,
            string? identificacion = null,
            string? telefono1 = null,
            string? telefono2 = null,
            string? email = null,
            string? direccion = null,
            string? observaciones = null)
        {
            SetData(
                nombre,
                identificacion,
                telefono1,
                telefono2,
                email,
                direccion,
                observaciones);

            UpdateTimestamp();
        }

        private void SetData(
            string nombre,
            string? identificacion,
            string? telefono1,
            string? telefono2,
            string? email,
            string? direccion,
            string? observaciones)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre del cliente es obligatorio.");
            

            nombre = nombre.Trim();

            if (nombre.Length > 150)
                throw new DomainException(
                    "El nombre del cliente no puede tener más de 150 caracteres.");

            Nombre = nombre;
            Identificacion = identificacion?.Trim();
            Telefono1 = telefono1?.Trim();
            Telefono2 = telefono2?.Trim();
            Email = email?.Trim();
            Direccion = direccion?.Trim();
            Observaciones = observaciones?.Trim();
        }

    }
}
