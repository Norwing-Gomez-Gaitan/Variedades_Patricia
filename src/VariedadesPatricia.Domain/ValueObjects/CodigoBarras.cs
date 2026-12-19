using System.Text.RegularExpressions;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.ValueObjects;

public record CodigoBarras
{
    public string Valor { get; init; }

    private CodigoBarras(string valor)
    {
        Valor = valor;
    }

    public static CodigoBarras Crear(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("El código de barras no puede estar vacío.");

        var valorLimpio = valor.Trim();

        // Validación básica: solo números y letras, entre 4 y 50 caracteres
        if (!Regex.IsMatch(valorLimpio, @"^[a-zA-Z0-9]{4,50}$"))
            throw new DomainException("El código de barras tiene un formato inválido. Debe contener entre 4 y 50 caracteres alfanuméricos.");

        return new CodigoBarras(valorLimpio);
    }

    public override string ToString() => Valor;
}
