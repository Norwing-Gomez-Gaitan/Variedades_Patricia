
using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Proveedor: ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public string? Ruc { get; private set; }
        public string? Telefono { get; private set; }
        public string? Email { get; private set; }
        public string? Direccion { get; private set; }
        public string? Contacto { get; private set; }
        public string? Observaciones { get; private set; }
        public ICollection<Compra> Compras { get; private set; }
        = new List<Compra>();

        private Proveedor()
        {
        }

        public Proveedor(
            string nombre,
            string? ruc = null,
            string? telefono = null,
            string? email = null,
            string? direccion = null,
            string? contacto = null,
            string? observaciones = null)
        {
            SetData(
                nombre,
                ruc,
                telefono,
                email,
                direccion,
                contacto,
                observaciones
                );
        }

        public void Actualizar(
            string nombre,
            string? ruc = null,
            string? telefono = null,
            string? email = null,
            string? direccion = null,
            string? contacto = null,
            string? observaciones = null)
        {
            SetData(
                nombre,
                ruc,
                telefono,
                email,
                direccion,
                contacto,
                observaciones);

            UpdateTimestamp();
        }

        private void SetData(
            string nombre, 
            string? ruc, 
            string? telefono, 
            string? email, 
            string? direccion, 
            string? contacto, 
            string? observaciones)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre del proveedor es obligatorio.");

            nombre = nombre.Trim();

            if (nombre.Length > 150)
                throw new DomainException(
                    "El nombre del proveedor no puede tener más de 150 caracteres.");

            Nombre = nombre;
            Ruc = ruc;
            Telefono = telefono?.Trim();
            Email = email?.Trim();
            Direccion = direccion?.Trim();
            Contacto = contacto?.Trim();
            Observaciones = observaciones?.Trim();
        }
    }
}
