using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class ProductoAtributo : BaseEntity
    {
        public int ProductoId { get; private set; }
        public Producto Producto { get; private set; } = null!;
        public int AtributoProductoId { get; private set; }
        public AtributoProducto AtributoProducto { get; private set; } = null!;
        public string Valor {  get; private set; } = string.Empty;

        private ProductoAtributo()
        {
        }

        public ProductoAtributo(int productoId, int atributoProductoId, string valor)
        {
            SetData(productoId, atributoProductoId, valor);
        }

        public void Actualizar(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new DomainException("El valor del atributo es obligatorio.");

            valor = valor.Trim();

            if (valor.Length > 300)
                throw new DomainException("El valor no puede tener más de 300 caracteres.");

            Valor = valor;
        }

        private void SetData(int productoId, int atributoProductoId, string valor)
        {
            if (productoId <= 0)
                throw new DomainException("El producto es obligatorio.");

            if (atributoProductoId <= 0)
                throw new DomainException("El atributo es obligatorio.");

            if (string.IsNullOrWhiteSpace(valor))
                throw new DomainException("El valor del atributo es obligatorio.");

            valor = valor.Trim();

            if (valor.Length > 300)
                throw new DomainException("El valor no puede tener más de 300 caracteres.");

            ProductoId = productoId;
            AtributoProductoId = atributoProductoId;
            Valor = valor;
        }

    }
}
