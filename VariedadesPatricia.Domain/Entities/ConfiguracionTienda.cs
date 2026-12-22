
using VariedadesPatricia.Domain.Common;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Entities
{
    public class ConfiguracionTienda : AuditableEntity
    {
        public string NombreTienda { get; private set; } = string.Empty;
        public string? RazonSocial { get; private set; }
        public string? Direccion { get; private set; }
        public string? Telefono1 { get; private set; }
        public string? Telefono2 { get; private set; }
        public string? CorreoElectronico { get; private set; }
        public Moneda MonedaPredeterminada { get; private set; }

        private ConfiguracionTienda()
        {
        }

        public ConfiguracionTienda(
            string nombreTienda,
            Moneda monedaPredeterminada)
        {
            ValidarNombreTienda(nombreTienda);
            ValidarMoneda(monedaPredeterminada);

            NombreTienda = nombreTienda.Trim();
            MonedaPredeterminada = monedaPredeterminada;
        }

        public void ActualizarInformacion(
            string nombreTienda,
            string? razonSocial,
            string? direccion,
            string? telefono1,
            string? telefono2,
            string? correoElectronico)
        {
            ValidarNombreTienda(nombreTienda);

            NombreTienda = nombreTienda.Trim();
            RazonSocial = NormalizarTexto(razonSocial);
            Direccion = NormalizarTexto(direccion);
            Telefono1 = NormalizarTexto(telefono1);
            Telefono2 = NormalizarTexto(telefono2);
            CorreoElectronico = NormalizarTexto(correoElectronico);

            UpdateTimestamp();
        }

        public void CambiarMonedaPredeterminada(Moneda moneda)
        {
            ValidarMoneda(moneda);

            if (MonedaPredeterminada == moneda)
                return;

            MonedaPredeterminada = moneda;

            UpdateTimestamp();
        }

        private static void ValidarNombreTienda(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException(
                    "El nombre de la tienda es obligatorio.");

            if (nombre.Trim().Length > 100)
                throw new DomainException(
                    "El nombre de la tienda no puede superar los 100 caracteres.");
        }

        private static void ValidarMoneda(Moneda moneda)
        {
            if (!Enum.IsDefined(typeof(Moneda), moneda))
                throw new DomainException(
                    "La moneda seleccionada no es válida.");
        }

        private static string? NormalizarTexto(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? null
                : valor.Trim();
        }
    }
}
