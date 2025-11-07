using AutomatizacionPOM.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class ParticionEquivalenciaStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaCompraPage nuevaCompraPage;

        public ParticionEquivalenciaStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            nuevaCompraPage = new NuevaCompraPage(driver);
        }

        // ==========================
        //  PASOS DE LA AUTOMATIZACIÓN
        // ==========================

        [When(@"selecciona tipo de documento para equivalencia '([^']*)'")]
        public void CuandoSeleccionaTipoDeDocumentoParaEquivalencia(string tipo)
        {
            nuevaCompraPage.SelectTypeDocument(tipo);
            Thread.Sleep(1000);
        }

        [When(@"ingresa número de documento para equivalencia '([^']*)'")]
        public void CuandoIngresaNumeroDeDocumentoParaEquivalencia(string documento)
        {
            // Reutilizamos método de ingreso de proveedor/documento
            nuevaCompraPage.EnterSupplierDocument(documento);
            Thread.Sleep(1500); // Espera para que el sistema valide automáticamente
        }

        [Then(@"el sistema muestra el mensaje esperado para equivalencia '([^']*)'")]
        public void EntoncesElSistemaMuestraElMensajeEsperadoParaEquivalencia(string mensajeEsperado)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Buscar el mensaje de error dentro de la ventana emergente con el XPath proporcionado
            var mensajePopup = driver.FindElements(By.XPath("/html/body/div[4]/div/div[2]")); // XPath del mensaje "Ocurrió un problema"

            string mensajeObtenido = mensajePopup.Count > 0 ? mensajePopup[0].Text.Trim() : "";

            // Log para verificar el mensaje obtenido
            Console.WriteLine($"Mensaje obtenido: '{mensajeObtenido}'");

            // Normalizamos ambos mensajes para que la comparación ignore mayúsculas/minúsculas
            string mensajeEsperadoNormalizado = mensajeEsperado.ToLower();
            string mensajeObtenidoNormalizado = mensajeObtenido.ToLower();

            // Validamos que ambos mensajes (esperado y obtenido) coincidan, ignorando mayúsculas/minúsculas
            Assert.IsTrue(
                mensajeObtenidoNormalizado.Contains(mensajeEsperadoNormalizado),
                $"❌ Mensaje esperado: '{mensajeEsperado}'\n🟡 Mensaje obtenido: '{mensajeObtenido}'"
            );
        }

    }
}
