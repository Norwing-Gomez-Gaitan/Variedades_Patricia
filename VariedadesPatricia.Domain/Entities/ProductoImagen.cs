using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class ProductoImagen : BaseEntity
    {
        public int ProductoId { get; private set; }

        public Producto Producto { get; private set; } = null!;

        public string Ruta { get; private set; } = string.Empty;

        public int Orden { get; private set; }

        public bool EsPrincipal { get; private set; }

        private ProductoImagen()
        {
        }

        public ProductoImagen(int productoId, string ruta, int orden, bool esPrincipal = false)
        {
            ValidarDatos(productoId, ruta, orden);

            ProductoId = productoId;

            Ruta = ruta.Trim();

            Orden = orden;

            EsPrincipal = esPrincipal;
        }

        public void Actualizar(string ruta, int orden)
        {
            ValidarDatos(ProductoId, ruta, orden);
            Ruta = ruta.Trim();
            Orden = orden;
        }

        public void EstablecerComoPrincipal()
        {
            EsPrincipal = true;
        }

        public void QuitarComoPrincipal()
        {
            EsPrincipal = false;
        }

        private static void ValidarDatos(int productoId,string ruta, int orden)
        {
            if (productoId <= 0)
            {
                throw new DomainException(
                    "El producto es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(ruta))
            {
                throw new DomainException(
                    "La ruta de la imagen es obligatoria.");
            }

            if (ruta.Trim().Length > 200)
            {
                throw new DomainException(
                    "La ruta de la imagen no puede tener más de 200 caracteres.");
            }

            if (orden < 0)
            {
                throw new DomainException(
                    "El orden no puede ser negativo.");
            }
        }
    }
}