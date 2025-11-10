using AutomatizacionPOM.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;
using System.Linq;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class TransicionEstadosStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaCompraPage nuevaCompraPage;

        public TransicionEstadosStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            nuevaCompraPage = new NuevaCompraPage(driver);
        }

        private void EsperarCarga()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d =>
            {
                var overlays = d.FindElements(By.CssSelector("div.block-ui-overlay"));
                return overlays.Count == 0 || !overlays.Any(o => o.Displayed);
            });
            Thread.Sleep(400);
        }

        private string DetectarResultado()
        {
            EsperarCarga();

            var inconsistencias = driver.FindElements(By.XPath("//h4[contains(text(),'INCONSISTENCIA')]"));
            if (inconsistencias.Any())
                return "INCONSISTENCIA(S):";

            return ""; 
        }

        private void CompletarCamposIncompletos()
        {
            EsperarCarga();

         
            var tipoActual = driver.FindElement(By.XPath("//span[contains(@id,'select2-tipo-comprobante-container')]")).Text;
            if (!tipoActual.Contains("Boleta"))
            {
                nuevaCompraPage.SelectTypeDocument("Boleta Electrónica");
                Console.WriteLine("Tipo de documento corregido a Boleta Electrónica.");
            }
            else
            {
                Console.WriteLine("Tipo de documento ya es Boleta Electrónica.");
            }

            Thread.Sleep(600);
            nuevaCompraPage.EnterSupplierDocument("75918001"); 
            Thread.Sleep(1000);

            Console.WriteLine("Campos parcialmente completados (flujo incompleto).");
        }

        private void CompletarCamposValidos()
        {
            EsperarCarga();

            
            var tipoActual = driver.FindElement(By.XPath("//span[contains(@id,'select2-tipo-comprobante-container')]")).Text;
            if (!tipoActual.Contains("Boleta"))
            {
                nuevaCompraPage.SelectTypeDocument("Boleta Electrónica");
                Console.WriteLine("Tipo de documento corregido a Boleta Electrónica.");
            }
            else
            {
                Console.WriteLine("Tipo de documento ya es Boleta Electrónica.");
            }

            EsperarCarga();

        
            try
            {
                var campoDocumento = driver.FindElements(By.XPath("//input[contains(@placeholder,'DNI') or contains(@placeholder,'RUC')]"))
                                           .FirstOrDefault();

                if (campoDocumento != null)
                {
                    campoDocumento.Clear();
                    campoDocumento.SendKeys("75918001");
                    Thread.Sleep(500);
                    campoDocumento.SendKeys(Keys.Enter);
                    Thread.Sleep(2500);

                   
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                    wait.Until(d => d.FindElements(By.XPath("//span[contains(@ng-bind,'razonSocial') or contains(@ng-bind,'nombre')]")).Any());
                    Console.WriteLine("DNI ingresado e identificado correctamente (proveedor visible).");
                }
                else
                {
                    Console.WriteLine("No se encontró campo de DNI/RUC.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al escribir DNI: {ex.Message}");
            }

           
            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, 300);");
            Thread.Sleep(500);

            nuevaCompraPage.EnterSeries("B001");
            Thread.Sleep(400);
            nuevaCompraPage.EnterDocumentNumber("00054789");
            Thread.Sleep(400);

           
            nuevaCompraPage.SelectProductByKeyword("adap");
            Thread.Sleep(1000);
            nuevaCompraPage.EnterProductAmount("150.00");
            Thread.Sleep(500);

            
            IntentarGuardarCompra();
            EsperarCarga();

            Console.WriteLine("Todos los campos válidos completados correctamente (DNI + Boleta).");
        }

        private void IntentarGuardarCompra()
        {
            EsperarCarga();
            var botonGuardar = driver.FindElement(By.XPath("//button[@title='GUARDAR COMPRA']"));

            if (botonGuardar.Enabled)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", botonGuardar);
                Thread.Sleep(400);
                botonGuardar.Click();
                Console.WriteLine("Click en 'Guardar Compra' ejecutado correctamente.");

                
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                try
                {
                    wait.Until(d => !d.FindElements(By.CssSelector(".swal-overlay--show-modal")).Any());
                    Console.WriteLine("Modal cerrado correctamente.");
                }
                catch
                {
                    Console.WriteLine("El modal no apareció o no se cerró correctamente.");
                }
            }
            else
            {
                Console.WriteLine("Botón 'Guardar Compra' deshabilitado, no se hace clic.");
            }
        }

    
        [When(@"el flujo se encuentra en el estado '([^']*)'")]
        public void CuandoElFlujoSeEncuentraEnElEstado(string estadoInicial)
        {
            Console.WriteLine($"Estado inicial: {estadoInicial}");
            EsperarCarga();

            if (estadoInicial == "Creada")
            {
                Console.WriteLine("Formulario vacío (estado Creada).");
            }
            else if (estadoInicial == "Incompleta")
            {
                CompletarCamposIncompletos();
                Console.WriteLine("Compra en estado Incompleta (faltan campos).");
            }
        }

        [When(@"el usuario ejecuta la acción '([^']*)'")]
        public void CuandoElUsuarioEjecutaLaAccion(string accion)
        {
            Console.WriteLine($"Acción: {accion}");
            EsperarCarga();

            switch (accion)
            {
                case "Rellenar algunos campos incompletos":
                    CompletarCamposIncompletos();
                    break;

                case "Completar todos los campos válidos":
                    CompletarCamposValidos();
                    break;

                default:
                    Console.WriteLine("Acción no reconocida.");
                    break;
            }
        }

        [Then(@"el sistema debería mostrar el resultado '([^']*)'")]
        public void EntoncesElSistemaDeberiaMostrarElResultado(string resultadoEsperado)
        {
            EsperarCarga();

            string resultadoObtenido = DetectarResultado();
            Console.WriteLine($"Esperado: '{resultadoEsperado}'");
            Console.WriteLine($"Obtenido: '{resultadoObtenido}'");

            Assert.AreEqual(
                resultadoEsperado.Trim(),
                resultadoObtenido.Trim(),
                $"Resultado incorrecto: esperado '{resultadoEsperado}' pero se obtuvo '{resultadoObtenido}'"
            );
        }
    }
}
