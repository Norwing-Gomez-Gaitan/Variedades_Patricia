using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class SubCategoria: ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; }
        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;
        public ICollection<Producto> Productos { get; private set; } = new List<Producto>();
        public ICollection<SubCategoriaAtributo> Atributos { get; private set; }
        = new List<SubCategoriaAtributo>();
        private SubCategoria()
        {
        }

        public SubCategoria(string nombre, int categoriaId, string? descripcion = null)
        {
            SetData(nombre, categoriaId, descripcion);
        }

        public void Actualizar(string nombre, int categoriaId, string? descripcion = null)
        {
            SetData(nombre, categoriaId, descripcion);
            UpdateTimestamp();
        }

        private void SetData(string nombre, int categoriaId, string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre de la subcategoría es obligatorio.");

            nombre = nombre.Trim();

            if(nombre.Length > 100)
                throw new DomainException("El nombre no puede tener más de 100 caracteres.");

            if (categoriaId <= 0)
                throw new DomainException("La categoría es obligatoria.");

            Nombre = nombre;
            CategoriaId = categoriaId;
            Descripcion = descripcion?.Trim();
        }
    }
}
