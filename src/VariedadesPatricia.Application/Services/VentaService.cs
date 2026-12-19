using VariedadesPatricia.Application.Common;
using VariedadesPatricia.Application.DTOs.Venta;
using VariedadesPatricia.Application.Interfaces;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;
using VariedadesPatricia.Domain.Interfaces;

namespace VariedadesPatricia.Application.Services;

public class VentaService : IVentaService
{
    private readonly IUnitOfWork _uow;

    public VentaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    /// <summary>
    /// Caso de uso principal: registrar una venta completa desde el POS.
    /// Todos los cambios (venta + stock de cada producto) ocurren en una sola transacción.
    /// </summary>
    public async Task<Result<VentaDto>> RegistrarVentaAsync(CrearVentaDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            if (dto.Items is null || !dto.Items.Any())
                return Result.Failure<VentaDto>("La venta debe tener al menos un producto.");

            var usuario = await _uow.Usuarios.ObtenerPorIdAsync(dto.UsuarioId, cancellationToken);
            if (usuario is null)
                return Result.Failure<VentaDto>("Usuario no encontrado.");

            var numeroVenta = await _uow.Ventas.GenerarNumeroVentaAsync(cancellationToken);
            var venta = Venta.Crear(numeroVenta, dto.UsuarioId, dto.ClienteId, dto.Observaciones);
            await _uow.Ventas.AgregarAsync(venta, cancellationToken);

            // Guardar la venta primero para obtener su Id
            await _uow.GuardarCambiosAsync(cancellationToken);

            // Agregar cada detalle (reduce stock en el dominio)
            foreach (var item in dto.Items)
            {
                var producto = await _uow.Productos.ObtenerPorIdAsync(item.ProductoId, cancellationToken);
                if (producto is null)
                    return Result.Failure<VentaDto>($"Producto con Id {item.ProductoId} no encontrado.");

                int stockAnterior = producto.StockActual;
                var detalle = DetalleVenta.Crear(venta, producto, item.Cantidad);

                // Registrar el movimiento de inventario
                var movimiento = MovimientoInventario.Crear(
                    producto.Id, dto.UsuarioId, TipoMovimiento.SalidaVenta,
                    item.Cantidad, stockAnterior, producto.StockActual,
                    $"Venta {numeroVenta}", venta.Id);

                _uow.Productos.Actualizar(producto);
            }

            // Confirmar la venta (calcula total y cambio)
            venta.Confirmar(dto.MontoRecibido, dto.Descuento);
            _uow.Ventas.Actualizar(venta);

            await _uow.GuardarCambiosAsync(cancellationToken);

            return await ObtenerPorIdAsync(venta.Id, cancellationToken);
        }
        catch (DomainException ex)
        {
            return Result.Failure<VentaDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<VentaDto>($"Error al registrar la venta: {ex.Message}");
        }
    }

    public async Task<Result<VentaDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var venta = await _uow.Ventas.ObtenerConDetallesAsync(id, cancellationToken);
            if (venta is null)
                return Result.Failure<VentaDto>("Venta no encontrada.");

            return Result.Success(MapToDto(venta));
        }
        catch (Exception ex)
        {
            return Result.Failure<VentaDto>($"Error al obtener la venta: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<VentaDto>>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, CancellationToken cancellationToken = default)
    {
        try
        {
            var ventas = await _uow.Ventas.ObtenerPorFechaAsync(desde, hasta, cancellationToken);
            var dtos = ventas.Select(MapToDto).ToList().AsReadOnly();
            return Result.Success<IReadOnlyList<VentaDto>>(dtos);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<VentaDto>>($"Error: {ex.Message}");
        }
    }

    public async Task<Result> AnularVentaAsync(int id, string motivo, CancellationToken cancellationToken = default)
    {
        try
        {
            var venta = await _uow.Ventas.ObtenerConDetallesAsync(id, cancellationToken);
            if (venta is null)
                return Result.Failure("Venta no encontrada.");

            venta.Anular(motivo);
            _uow.Ventas.Actualizar(venta);
            await _uow.GuardarCambiosAsync(cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al anular la venta: {ex.Message}");
        }
    }

    // ── Mappings ──────────────────────────────────────────────────────────
    private static VentaDto MapToDto(Venta v) => new(
        v.Id,
        v.NumeroVenta,
        v.FechaVenta,
        v.Subtotal,
        v.Descuento,
        v.Total,
        v.MontoRecibido,
        v.Cambio,
        v.Estado,
        v.Estado switch
        {
            EstadoVenta.Pendiente => "Pendiente",
            EstadoVenta.Completada => "Completada",
            EstadoVenta.Anulada => "Anulada",
            _ => "Desconocido"
        },
        v.ClienteId,
        v.Cliente?.NombreCompleto,
        v.UsuarioId,
        v.Usuario?.NombreCompleto ?? string.Empty,
        v.Observaciones,
        v.Detalles.Select(d => new DetalleVentaDto(
            d.ProductoId,
            d.Producto?.Nombre ?? string.Empty,
            d.Cantidad,
            d.PrecioUnitario,
            d.Subtotal
        )).ToList().AsReadOnly()
    );
}
