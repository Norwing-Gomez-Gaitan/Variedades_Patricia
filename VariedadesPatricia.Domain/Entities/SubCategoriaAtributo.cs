using System.Security.Cryptography.X509Certificates;
using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class SubCategoriaAtributo : BaseEntity
    {
        public int SubCategoriaId { get; private set; }
        public SubCategoria SubCategoria { get; private set; } = null!;
        public int AtributoProductoId { get; private set; }
        public AtributoProducto AtributoProducto { get; private set; } = null!;
        public bool EsObligatorio { get; private set; }
        public int Orden { get; private set; }

        private SubCategoriaAtributo()
        {
        }

        public SubCategoriaAtributo(
            int subCategoriaId,
            int atributoProductoId,
            bool esObligatorio,
            int orden)
        {
            if (subCategoriaId <= 0)
                throw new DomainException("La categoría es obligatoria.");

            if (atributoProductoId <= 0)
                throw new DomainException("El atributo es obligatorio.");

            if (orden < 0)
                throw new DomainException("El orden no puede ser negativo.");

            SubCategoriaId = subCategoriaId;
            AtributoProductoId = atributoProductoId;
            EsObligatorio = esObligatorio;
            Orden = orden;
        }

        public void Actualizar(bool esObligatorio, int orden)
        {
            if (orden < 0)
                throw new DomainException("El orden no puede ser negativo.");

            EsObligatorio = esObligatorio;
            Orden = orden; 
        }
    }
}
