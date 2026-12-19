using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.ValueObjects;

public record Dinero
{
    public decimal Monto { get; init; }
    public string Moneda { get; init; }

    private Dinero(decimal monto, string moneda)
    {
        Monto = monto;
        Moneda = moneda;
    }

    public static Dinero Crear(decimal monto, string moneda = "MXN")
    {
        if (monto < 0)
            throw new DomainException("El monto de dinero no puede ser negativo.");
            
        if (string.IsNullOrWhiteSpace(moneda))
            throw new DomainException("La moneda no puede estar vacía.");

        return new Dinero(Math.Round(monto, 2), moneda.Trim().ToUpper());
    }

    public static Dinero Cero(string moneda = "MXN") => new(0, moneda);

    public static Dinero operator +(Dinero a, Dinero b)
    {
        ValidarMismaMoneda(a, b);
        return new Dinero(a.Monto + b.Monto, a.Moneda);
    }

    public static Dinero operator -(Dinero a, Dinero b)
    {
        ValidarMismaMoneda(a, b);
        var resultado = a.Monto - b.Monto;
        if (resultado < 0)
            throw new DomainException("La resta de dinero resultó en un monto negativo.");
            
        return new Dinero(resultado, a.Moneda);
    }

    public static Dinero operator *(Dinero a, int multiplicador)
    {
        return new Dinero(a.Monto * multiplicador, a.Moneda);
    }

    private static void ValidarMismaMoneda(Dinero a, Dinero b)
    {
        if (a.Moneda != b.Moneda)
            throw new DomainException($"No se pueden operar montos con distintas monedas: {a.Moneda} y {b.Moneda}.");
    }

    public override string ToString() => $"{Monto:C2} {Moneda}";
}
