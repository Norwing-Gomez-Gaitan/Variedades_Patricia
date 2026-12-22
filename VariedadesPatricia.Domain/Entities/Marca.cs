using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Marca : ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; }
        // Relación con productos
        public ICollection<Producto> Productos { get; private set; } 
            = new List<Producto>();
        public ICollection<MarcaCategoria> MarcasCategorias { get; private set; } 
            = new List<MarcaCategoria>();

        private Marca()
        {
        }

        public Marca(string nombre, string? descripcion = null)
        {
            SetData(nombre, descripcion);
        }

        public void Actualizar(string nombre, string? descripcion)
        {
            SetData(nombre, descripcion);
            UpdateTimestamp();
        }

        private void SetData(string nombre, string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre de la marca es obligatorio.");

            nombre = nombre.Trim();

            if (nombre.Length > 100)
                throw new DomainException("El nombre de la marca no puede tener más de 100 caracteres.");

            Nombre = nombre;
            Descripcion = descripcion?.Trim();
        }
    }
}
