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

        [When(@"selecciona tipo de documento para equivalencia '([^']*)'")]
        public void CuandoSeleccionaTipoDeDocumentoParaEquivalencia(string tipo)
        {
            nuevaCompraPage.SelectTypeDocument(tipo);
            Thread.Sleep(1000);
        }

        [When(@"ingresa número de documento para equivalencia '([^']*)'")]
        public void CuandoIngresaNumeroDeDocumentoParaEquivalencia(string documento)
        {
            
            nuevaCompraPage.EnterSupplierDocument(documento);
            Thread.Sleep(1500); 
        }

        [Then(@"el sistema espera el mensaje esperado para equivalencia '([^']*)'")]
        public void EntoncesElSistemaMuestraElMensajeEsperadoParaEquivalencia(string mensajeEsperado)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            
            var mensajePopup = driver.FindElements(By.XPath("/html/body/div[4]/div/div[2]")); 

            string mensajeObtenido = mensajePopup.Count > 0 ? mensajePopup[0].Text.Trim() : "";

           
            Console.WriteLine($"Mensaje obtenido: '{mensajeObtenido}'");

           
            string mensajeEsperadoNormalizado = mensajeEsperado.ToLower();
            string mensajeObtenidoNormalizado = mensajeObtenido.ToLower();

            
            Assert.IsTrue(
                mensajeObtenidoNormalizado.Contains(mensajeEsperadoNormalizado),
                $"❌ Mensaje esperado: '{mensajeEsperado}'\n🟡 Mensaje obtenido: '{mensajeObtenido}'"
            );
        }

    }
}
