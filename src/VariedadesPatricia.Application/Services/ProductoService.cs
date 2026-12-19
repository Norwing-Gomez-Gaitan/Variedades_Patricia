using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Producto;
using VariedadesPatricia.Application.Interfaces;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;
using VariedadesPatricia.Domain.Interfaces;

namespace VariedadesPatricia.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _uow;

    public ProductoService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<IReadOnlyList<ProductoDto>>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var productos = await _uow.Productos.ObtenerTodosAsync(cancellationToken);
            var dtos = productos.Select(MapToDto).ToList().AsReadOnly();
            return Result.Success<IReadOnlyList<ProductoDto>>(dtos);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<ProductoDto>>($"Error al obtener productos: {ex.Message}");
        }
    }

    public async Task<Result<ProductoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var producto = await _uow.Productos.ObtenerConDetallesAsync(id, cancellationToken);
            if (producto is null)
                return Result.Failure<ProductoDto>("Producto no encontrado.");

            return Result.Success(MapToDto(producto));
        }
        catch (Exception ex)
        {
            return Result.Failure<ProductoDto>($"Error al obtener el producto: {ex.Message}");
        }
    }

    public async Task<Result<ProductoDto>> ObtenerPorCodigoBarrasAsync(string codigoBarras, CancellationToken cancellationToken = default)
    {
        try
        {
            var producto = await _uow.Productos.ObtenerPorCodigoBarrasAsync(codigoBarras, cancellationToken);
            if (producto is null)
                return Result.Failure<ProductoDto>("No se encontró un producto con ese código de barras.");

            return Result.Success(MapToDto(producto));
        }
        catch (Exception ex)
        {
            return Result.Failure<ProductoDto>($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ProductoDto>>> BuscarAsync(string termino, CancellationToken cancellationToken = default)
    {
        try
        {
            var productos = await _uow.Productos.BuscarPorNombreAsync(termino, cancellationToken);
            var dtos = productos.Select(MapToDto).ToList().AsReadOnly();
            return Result.Success<IReadOnlyList<ProductoDto>>(dtos);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<ProductoDto>>($"Error en la búsqueda: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ProductoDto>>> ObtenerConStockBajoAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var productos = await _uow.Productos.ObtenerConStockBajoAsync(cancellationToken);
            var dtos = productos.Select(MapToDto).ToList().AsReadOnly();
            return Result.Success<IReadOnlyList<ProductoDto>>(dtos);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<ProductoDto>>($"Error: {ex.Message}");
        }
    }

    public async Task<Result<ProductoDto>> CrearAsync(CrearProductoDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validar que la categoría existe
            var categoriaExiste = await _uow.Categorias.ExisteAsync(c => c.Id == dto.CategoriaId, cancellationToken);
            if (!categoriaExiste)
                return Result.Failure<ProductoDto>("La categoría seleccionada no existe.");

            // Validar código de barras único
            if (!string.IsNullOrWhiteSpace(dto.CodigoBarras))
            {
                var codigoExiste = await _uow.Productos.ExisteAsync(
                    p => p.CodigoBarras == dto.CodigoBarras, cancellationToken);
                if (codigoExiste)
                    return Result.Failure<ProductoDto>("Ya existe un producto con ese código de barras.");
            }

            var producto = Producto.Crear(
                dto.Nombre,
                dto.PrecioCompra,
                dto.PrecioVenta,
                dto.StockInicial,
                dto.StockMinimo,
                dto.CategoriaId,
                dto.Descripcion,
                dto.CodigoBarras,
                dto.ProveedorId);

            await _uow.Productos.AgregarAsync(producto, cancellationToken);
            await _uow.GuardarCambiosAsync(cancellationToken);

            return await ObtenerPorIdAsync(producto.Id, cancellationToken);
        }
        catch (DomainException ex)
        {
            return Result.Failure<ProductoDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<ProductoDto>($"Error al crear el producto: {ex.Message}");
        }
    }

    public async Task<Result> ActualizarAsync(ActualizarProductoDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var producto = await _uow.Productos.ObtenerPorIdAsync(dto.Id, cancellationToken);
            if (producto is null)
                return Result.Failure("Producto no encontrado.");

            // Validar código de barras único (excluyendo el mismo producto)
            if (!string.IsNullOrWhiteSpace(dto.CodigoBarras))
            {
                var codigoExiste = await _uow.Productos.ExisteAsync(
                    p => p.CodigoBarras == dto.CodigoBarras && p.Id != dto.Id, cancellationToken);
                if (codigoExiste)
                    return Result.Failure("Ya existe otro producto con ese código de barras.");
            }

            producto.Actualizar(
                dto.Nombre,
                dto.PrecioCompra,
                dto.PrecioVenta,
                dto.StockMinimo,
                dto.CategoriaId,
                dto.Descripcion,
                dto.CodigoBarras,
                dto.ProveedorId);

            _uow.Productos.Actualizar(producto);
            await _uow.GuardarCambiosAsync(cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al actualizar el producto: {ex.Message}");
        }
    }

    public async Task<Result> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var producto = await _uow.Productos.ObtenerPorIdAsync(id, cancellationToken);
            if (producto is null)
                return Result.Failure("Producto no encontrado.");

            // Soft delete — solo desactivar, no borrar físicamente para preservar historial
            _uow.Productos.Eliminar(producto);
            await _uow.GuardarCambiosAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al eliminar el producto: {ex.Message}");
        }
    }

    public async Task<Result> AjustarStockAsync(int productoId, int cantidad, string motivo, int usuarioId, CancellationToken cancellationToken = default)
    {
        try
        {
            var producto = await _uow.Productos.ObtenerPorIdAsync(productoId, cancellationToken);
            if (producto is null)
                return Result.Failure("Producto no encontrado.");

            int stockAnterior = producto.StockActual;

            if (cantidad > 0)
                producto.AumentarStock(cantidad);
            else if (cantidad < 0)
                producto.ReducirStock(Math.Abs(cantidad));
            else
                return Result.Failure("La cantidad de ajuste no puede ser cero.");

            var tipo = cantidad > 0 ? TipoMovimiento.AjustePositivo : TipoMovimiento.AjusteNegativo;
            var movimiento = MovimientoInventario.Crear(
                productoId, usuarioId, tipo,
                Math.Abs(cantidad), stockAnterior, producto.StockActual, motivo);

            _uow.Productos.Actualizar(producto);
            await _uow.GuardarCambiosAsync(cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al ajustar stock: {ex.Message}");
        }
    }

    // ── Mappings ──────────────────────────────────────────────────────────
    private static ProductoDto MapToDto(Producto p) => new(
        p.Id,
        p.Nombre,
        p.Descripcion,
        p.CodigoBarras,
        p.PrecioCompra,
        p.PrecioVenta,
        p.StockActual,
        p.StockMinimo,
        p.TieneStockBajo,
        p.SinStock,
        p.Imagen,
        p.CategoriaId,
        p.Categoria?.Nombre ?? string.Empty,
        p.ProveedorId,
        p.Proveedor?.Nombre,
        p.Activo
    );
}
