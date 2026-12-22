
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VariedadesPatricia.Domain.Entities;
using VariedadesPatricia.Domain.Enums;
using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Tests.Entities
{
    [TestClass]
    public class ConfiguracionTiendaTests
    {
        // Método auxiliar para verificar excepciones.
        private static void VerificarDomainException(Action accion)
        {
            try
            {
                accion();
                Assert.Fail("Se esperaba una DomainException.");
            }
            catch (DomainException)
            {
                // Excepción esperada.
            }
        }

        // 1. Crear tienda con nombre válido.
        [TestMethod]
        public void Constructor_NombreValido_CreaConfiguracionCorrectamente()
        {
            var tienda = new ConfiguracionTienda(
                "Variedades Patricia",
                Moneda.Cordoba
            );

            Assert.AreEqual("Variedades Patricia", tienda.NombreTienda);
            Assert.AreEqual(Moneda.Cordoba, tienda.MonedaPredeterminada);
        }

        // 2. Crear tienda sin nombre.
        [TestMethod]
        public void Constructor_NombreVacio_LanzaDomainException()
        {
            VerificarDomainException(() =>
                new ConfiguracionTienda("", Moneda.Cordoba)
            );
        }

        // 3. Crear tienda con moneda inválida.
        [TestMethod]
        public void Constructor_MonedaInvalida_LanzaDomainException()
        {
            VerificarDomainException(() =>
                new ConfiguracionTienda(
                    "Variedades Patricia",
                    (Moneda)999
                )
            );
        }

        // 4. Actualizar información correctamente.
        [TestMethod]
        public void ActualizarInformacion_NombreValido_ActualizaCorrectamente()
        {
            var tienda = new ConfiguracionTienda(
                "Variedades Patricia",
                Moneda.Cordoba
            );

            tienda.ActualizarInformacion(
                "Variedades Patricia Nicaragua",
                "Variedades Patricia",
                "Santa María de Pantasma",
                "88888888",
                "77777777",
                "tienda@ejemplo.com"
            );

            Assert.AreEqual("Variedades Patricia Nicaragua", tienda.NombreTienda);
            Assert.AreEqual("Variedades Patricia", tienda.RazonSocial);
            Assert.AreEqual("Santa María de Pantasma", tienda.Direccion);
            Assert.AreEqual("88888888", tienda.Telefono1);
            Assert.AreEqual("77777777", tienda.Telefono2);
            Assert.AreEqual("tienda@ejemplo.com", tienda.CorreoElectronico);
        }

        // 5. Actualizar con nombre vacío.
        [TestMethod]
        public void ActualizarInformacion_NombreVacio_LanzaDomainException()
        {
            var tienda = new ConfiguracionTienda(
                "Variedades Patricia",
                Moneda.Cordoba
            );

            VerificarDomainException(() =>
                tienda.ActualizarInformacion(
                    " ",
                    null,
                    null,
                    null,
                    null,
                    null
                )
            );

            Assert.AreEqual("Variedades Patricia", tienda.NombreTienda);
        }

        // 6. Cambiar de córdobas a dólares.
        [TestMethod]
        public void CambiarMonedaPredeterminada_MonedaDiferente_CambiaCorrectamente()
        {
            var tienda = new ConfiguracionTienda(
                "Variedades Patricia",
                Moneda.Cordoba
            );

            tienda.CambiarMonedaPredeterminada(Moneda.Dolar);

            Assert.AreEqual(Moneda.Dolar, tienda.MonedaPredeterminada);
        }

        // 7. Cambiar a la misma moneda.
        [TestMethod]
        public void CambiarMonedaPredeterminada_MismaMoneda_NoRealizaCambios()
        {
            var tienda = new ConfiguracionTienda(
                "Variedades Patricia",
                Moneda.Cordoba
            );

            tienda.CambiarMonedaPredeterminada(Moneda.Cordoba);

            Assert.AreEqual(Moneda.Cordoba, tienda.MonedaPredeterminada);
        }
    }
}
