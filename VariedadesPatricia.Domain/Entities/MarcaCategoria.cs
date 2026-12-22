using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class MarcaCategoria : AuditableEntity
    {
        public int MarcaId { get; private set; }
        public Marca Marca { get; private set; } = null!;
        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;
        public int? SubCategoriaId { get; private set; }
        public SubCategoria? SubCategoria { get; private set; }

        private MarcaCategoria()
        {
        }

        public MarcaCategoria(int marcaId, int categoriaId, int? subCategoriaId = null)
        {
            if (marcaId <= 0)
                throw new DomainException("La marca es obligatoria.");

            if (categoriaId <= 0)
                throw new DomainException("La categoría es obligatoria.");

            if (subCategoriaId.HasValue && subCategoriaId.Value <= 0)
                throw new DomainException("La subcategoría no es válida.");

            MarcaId = marcaId;
            CategoriaId = categoriaId;
            SubCategoriaId = subCategoriaId;
        }
    }
}
