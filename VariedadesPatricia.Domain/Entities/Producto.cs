using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class Producto : ActivableEntity
    {
        public string Codigo { get; private set; } = string.Empty;        // SKU interno
        public string? CodigoBarra { get; private set; }                  // UPC/EAN del fabricante
        public string? Modelo { get; private set; }
        public int MesesGarantia { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; }
        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;
        public int? SubCategoriaId { get; private set; }
        public SubCategoria? SubCategoria { get; private set; } = null!;
        public int MarcaId { get; private set; }
        public Marca Marca { get; private set; } = null!;
        public int UnidadMedidaId { get; private set; }
        public UnidadMedida UnidadMedida { get; private set; } = null!;
        public decimal PrecioCompra { get; private set; }
        public decimal PrecioVenta { get; private set; }
        public decimal Stock { get; private set; }
        public decimal StockMinimo { get; private set; }
        public string? Observaciones { get; private set; }
        public ICollection<ProductoImagen> Imagenes { get; private set; }
            = new List<ProductoImagen>();
        public ICollection<ProductoAtributo> Atributos { get; private set; }
            = new List<ProductoAtributo>();

        private Producto()
        {
        }

        public Producto(
            string codigo,
            string nombre,
            int categoriaId,
            int? subCategoriaId,
            int marcaId,
            int unidadMedidaId,
            decimal precioCompra,
            decimal precioVenta,
            decimal stockMinimo,
            int mesesGarantia = 0,
            string? modelo = null,
            string? codigoBarra = null,
            string? descripcion = null,
            string? observaciones = null)
        {
            ValidarCodigo(codigo);
            ValidarCodigoBarra(codigoBarra);
            ValidarModelo(modelo);
            ValidarMesesGarantia(mesesGarantia);

            ValidarDatos(
                nombre,
                categoriaId,
                subCategoriaId,
                marcaId,
                unidadMedidaId,
                precioCompra,
                precioVenta,
                stockMinimo);

            Codigo = codigo.Trim();
            CodigoBarra = codigoBarra?.Trim();
            Modelo = modelo?.Trim();
            MesesGarantia = mesesGarantia;

            Nombre = nombre.Trim();

            Descripcion = descripcion?.Trim();

            CategoriaId = categoriaId;

            SubCategoriaId = subCategoriaId;

            MarcaId = marcaId;

            UnidadMedidaId = unidadMedidaId;

            PrecioCompra = precioCompra;

            PrecioVenta = precioVenta;

            Stock = 0;

            StockMinimo = stockMinimo;

            Observaciones = observaciones?.Trim();
        }

        private static void ValidarCodigoBarra(string? codigoBarra)
        {
            if (string.IsNullOrWhiteSpace(codigoBarra))
                return;

            if (codigoBarra.Trim().Length > 50)
            {
                throw new DomainException(
                    "El código de barras no puede tener más de 50 caracteres.");
            }
        }

        public void Actualizar(
            string nombre,
            int categoriaId,
            int? subCategoriaId,
            int marcaId,
            int unidadMedidaId,
            decimal precioCompra,
            decimal precioVenta,
            decimal stockMinimo,
            int mesesGarantia = 0,
            string? modelo = null,
            string? codigoBarra = null,
            string? descripcion = null,
            string? observaciones = null)
        {
            ValidarDatos(
                nombre,
                categoriaId,
                subCategoriaId,
                marcaId,
                unidadMedidaId,
                precioCompra,
                precioVenta,
                stockMinimo);
            ValidarCodigoBarra(codigoBarra);
            ValidarModelo(modelo);
            ValidarMesesGarantia(mesesGarantia);

            CodigoBarra = codigoBarra?.Trim();
            Modelo = modelo?.Trim();
            MesesGarantia = mesesGarantia;


            Nombre = nombre.Trim();

            Descripcion = descripcion?.Trim();

            CategoriaId = categoriaId;

            SubCategoriaId = subCategoriaId;

            MarcaId = marcaId;

            UnidadMedidaId = unidadMedidaId;

            PrecioCompra = precioCompra;

            PrecioVenta = precioVenta;

            StockMinimo = stockMinimo;

            Observaciones = observaciones?.Trim();

            UpdateTimestamp();
        }

        private static void ValidarModelo(string? modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo))
                return;

            if (modelo.Trim().Length > 100)
                throw new DomainException(
                    "El modelo no puede tener más de 100 caracteres.");
        }

        private static void ValidarMesesGarantia(int? mesesGarantia)
        {
            if (!mesesGarantia.HasValue)
                return;

            if (mesesGarantia < 0)
            {
                throw new DomainException(
                    "Los meses de garantía no pueden ser negativos.");
            }
        }

        private static void ValidarCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new DomainException(
                    "El código del producto es obligatorio.");
            }

            if (codigo.Trim().Length > 50)
            {
                throw new DomainException(
                    "El código no puede tener más de 50 caracteres.");
            }
        }

        private static void ValidarDatos(
            string nombre,
            int categoriaId,
            int? subCategoriaId,
            int marcaId,
            int unidadMedidaId,
            decimal precioCompra,
            decimal precioVenta,
            decimal stockMinimo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new DomainException(
                    "El nombre del producto es obligatorio.");
            }

            if (nombre.Trim().Length > 200)
            {
                throw new DomainException(
                    "El nombre no puede tener más de 200 caracteres.");
            }

            if (categoriaId <= 0)
            {
                throw new DomainException(
                    "La categoría es obligatoria.");
            }

            if (subCategoriaId.HasValue && subCategoriaId.Value <= 0)
            {
                throw new DomainException(
                    "La subcategoría no es válida.");
            }

            if (marcaId <= 0)
            {
                throw new DomainException(
                    "La marca es obligatoria.");
            }

            if (unidadMedidaId <= 0)
            {
                throw new DomainException(
                    "La unidad de medida es obligatoria.");
            }

            if (precioVenta < precioCompra)
            {
                throw new DomainException(
                    "El precio de venta no puede ser menor al precio de compra.");
            }

            if (precioCompra < 0)
            {
                throw new DomainException(
                    "El precio de compra no puede ser negativo.");
            }

            if (precioVenta < 0)
            {
                throw new DomainException(
                    "El precio de venta no puede ser negativo.");
            }

            if (stockMinimo < 0)
            {
                throw new DomainException(
                    "El stock mínimo no puede ser negativo.");
            }
        }

        public void AumentarStock(decimal cantidad)
        {
            if (cantidad <= 0)
                throw new DomainException("La cantidad debe ser mayor que cero");

            Stock += cantidad;
            UpdateTimestamp();
        }

        public void DisminuirStock(decimal cantidad)
        {
            if (cantidad <= 0)
                throw new DomainException("La cantidad debe ser mayor que cero");

            if (Stock < cantidad)
                throw new DomainException("No hay suficiente stock disponible");

            Stock -= cantidad;
            UpdateTimestamp();
        }

        public void AgregarImagen(ProductoImagen imagen)
        {
            if (imagen is null)
                throw new DomainException("La imagen es obligatoria.");

            if (imagen.EsPrincipal && Imagenes.Any(x => x.EsPrincipal))
                throw new DomainException("El producto ya tiene una imagen principal.");

            Imagenes.Add(imagen);
            UpdateTimestamp();
        }

        public void EliminarImagen(ProductoImagen imagen)
        {
            if (imagen is null)
                throw new DomainException("La imagen es obligatoria.");

            if (imagen.EsPrincipal && Imagenes.Count > 1)
                throw new DomainException(
                    "Debe seleccionar otra imagen como principal antes de eliminarla.");

            if (!Imagenes.Remove(imagen))
                throw new DomainException("La imagen no pertenece al producto");

            UpdateTimestamp();
        }

        public void EstablecerImagenPrincipal(int imagenId)
        {
            var imagen = Imagenes.FirstOrDefault(x => x.Id == imagenId);

            if (imagen is null)
                throw new DomainException("La imagen no pertenece al producto.");

            foreach (var item in Imagenes)
                item.QuitarComoPrincipal();

            imagen.EstablecerComoPrincipal();
            UpdateTimestamp();
        }
    }
}
