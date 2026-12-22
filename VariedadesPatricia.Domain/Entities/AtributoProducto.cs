using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class AtributoProducto : ActivableEntity
    {
        public string Nombre { get; private set; } = string.Empty;
        public TipoDatoAtributo TipoDato { get; private set; }
        public ICollection<SubCategoriaAtributo> SubCategorias { get; private set; }
        = new List<SubCategoriaAtributo>();
        public ICollection<ProductoAtributo> Productos { get; private set; }
        = new List<ProductoAtributo>();

        private AtributoProducto()
        {
        }

        public AtributoProducto(string nombre, TipoDatoAtributo tipoDato)
        {
            SetData(nombre, tipoDato);
        }

        public void Actualizar(string nombre, TipoDatoAtributo tipoDato)
        {
            SetData(nombre, tipoDato);
            UpdateTimestamp();
        }

        private void SetData(string nombre, TipoDatoAtributo tipoDato)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre del atributo es obligatorio.");

            nombre = nombre.Trim();

            if (nombre.Length > 100)
                throw new DomainException("El nombre no puede tener más de 100 caracteres.");

            Nombre = nombre;
            TipoDato = tipoDato;
        }

    }
}
