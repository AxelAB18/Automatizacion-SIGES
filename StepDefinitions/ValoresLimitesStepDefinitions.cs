using AutomatizacionPOM.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class ValoresLimiteStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaCompraPage nuevaCompra;

        public ValoresLimiteStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            this.nuevaCompra = new NuevaCompraPage(driver);
        }

        [When("ingresa número de documento {string}")]
        public void WhenIngresaNumeroDeDocumento(string numero)
        {
            // Reiniciar el formulario antes de cada prueba
            driver.Navigate().Refresh();
            Thread.Sleep(2500);

            // Esperar a que el campo proveedor sea visible nuevamente
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var proveedorField = wait.Until(ExpectedConditions.ElementIsVisible(NuevaCompraPage.selCustomerSelect));

            //Limpiar y escribir el nuevo valor
            proveedorField.Clear();
            proveedorField.SendKeys(numero);
            proveedorField.SendKeys(Keys.Enter);

            Thread.Sleep(2000);
        }



        [Then("el sistema muestra el mensaje esperado {string}")]
        public void ThenElSistemaMuestraElMensajeEsperado(string resultadoEsperado)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            // Buscar si aparece algún mensaje de inconsistencia
            var mensajes = driver.FindElements(By.XPath("//*[contains(text(),'problema') or contains(text(),'documento de identidad')]"));

            if (mensajes.Any())
            {
                Console.WriteLine("🔴 Mensaje detectado: " + mensajes[0].Text);
                if (!resultadoEsperado.Contains("problema"))
                {
                    throw new Exception($"❌ Se esperaba flujo normal, pero se detectó error: {mensajes[0].Text}");
                }
            }
            else
            {
                Console.WriteLine("🟢 No se detectó mensaje de error, flujo normal.");
                if (!resultadoEsperado.Contains("Flujo normal"))
                {
                    throw new Exception("❌ Se esperaba error, pero no se detectó ningún mensaje.");
                }
            }

            Thread.Sleep(1000);
        }
    }
}
