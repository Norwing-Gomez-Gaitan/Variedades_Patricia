using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class UnidadMedida : ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public string Abreviatura { get; private set; } = string.Empty;
        public string? Descripcion { get; private set;  }
        public ICollection<Producto> Productos { get; private set; } = new List<Producto>();

        private UnidadMedida()
        {
        }

        public UnidadMedida(string nombre, string abreviatura, string? descripcion = null)
        {
            SetData(nombre, abreviatura, descripcion);
        }

        public void Actualizar(string nombre, string abreviatura, string? descripcion = null)
        {
            SetData(nombre, abreviatura, descripcion);
            UpdateTimestamp();
        }

        private void SetData(string nombre, string abreviatura, string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException(
                    "El nombre de la unidad de medida es obligatorio.");

            if (string.IsNullOrWhiteSpace(abreviatura))
                throw new DomainException(
                    "La abreviatura de la unidad de medida es obligatoria.");

            nombre = nombre.Trim();
            abreviatura = abreviatura.Trim();

            if (nombre.Length > 50)
                throw new DomainException(
                    "El nombre no puede tener más de 50 caracteres.");

            if (abreviatura.Length > 10)
                throw new DomainException(
                    "La abreviatura no puede tener más de 10 caracteres.");

            Nombre = nombre;
            Abreviatura = abreviatura;
            Descripcion = descripcion?.Trim();
        }
    }
}
