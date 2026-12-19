using FluentValidation;
using VariedadesPatricia.Application.DTOs.Venta;

namespace VariedadesPatricia.Application.Validators;

public class CrearVentaValidator : AbstractValidator<CrearVentaDto>
{
    public CrearVentaValidator()
    {
        RuleFor(x => x.UsuarioId)
            .GreaterThan(0).WithMessage("El ID del usuario/cajero es obligatorio.");

        RuleFor(x => x.Descuento)
            .GreaterThanOrEqualTo(0).WithMessage("El descuento no puede ser negativo.");

        RuleFor(x => x.MontoRecibido)
            .GreaterThanOrEqualTo(0).WithMessage("El monto recibido no puede ser negativo.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("La venta debe contener al menos un producto.");

        RuleForEach(x => x.Items).ChildRules(items =>
        {
            items.RuleFor(i => i.ProductoId)
                .GreaterThan(0).WithMessage("ID de producto inválido en el carrito.");
                
            items.RuleFor(i => i.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad vendida de cada producto debe ser mayor a cero.");
        });
    }
}
