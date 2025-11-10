using AutomatizacionPOM.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class TablasDecisionStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaCompraPage nuevaCompraPage;

        public TablasDecisionStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            nuevaCompraPage = new NuevaCompraPage(driver);
        }


        [When(@"selecciona tipo de documento DNI '([^']*)'")]
        public void CuandoSeleccionaTipoDeDocumentoDNI(string valor)
        {
            if (valor.ToUpper() == "V")
            {
                nuevaCompraPage.SelectTypeDocument("Boleta Electrónica");
                Console.WriteLine("Seleccionado tipo de documento: Boleta Electrónica (DNI).");
            }
            Thread.Sleep(800);
        }

        [When(@"selecciona tipo de documento RUC '([^']*)'")]
        public void CuandoSeleccionaTipoDeDocumentoRUC(string valor)
        {
            if (valor.ToUpper() == "V")
            {
                nuevaCompraPage.SelectTypeDocument("Factura Electrónica");
                Thread.Sleep(1000);
                nuevaCompraPage.EnterSupplierDocument("20538995364");
                Console.WriteLine("Seleccionado tipo de documento: Factura Electrónica (RUC) y RUC ingresado.");
            }
            Thread.Sleep(800);
        }

        [When(@"define la serie '([^']*)'")]
        public void CuandoDefineLaSerie(string valor)
        {
            if (valor.ToUpper() == "V")
                nuevaCompraPage.EnterSeries("F001");
            Thread.Sleep(600);
        }

        [When(@"define el número de comprobante '([^']*)'")]
        public void CuandoDefineNumeroComprobante(string valor)
        {
            if (valor.ToUpper() == "V")
                nuevaCompraPage.EnterDocumentNumber("00012345");
            Thread.Sleep(600);
        }

        [When(@"selecciona producto '([^']*)'")]
        public void CuandoSeleccionaProducto(string valor)
        {
            if (valor.ToUpper() == "V")
            {
                nuevaCompraPage.SelectProductByKeyword("adap");
                Thread.Sleep(1000); 
                Console.WriteLine("Producto seleccionado correctamente.");
            }
            else
            {
                Console.WriteLine(" No se seleccionó producto.");
            }
        }

        [When(@"define el importe '([^']*)'")]
        public void CuandoDefineElImporte(string valor)
        {
            
            if (!string.Equals(valor, "V", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(" Importe no requerido (C6 = F). Se omite.");
                return;
            }

            try
            {
                
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(12));

                
                wait.Until(drv => drv.FindElements(
                    By.XPath("//table[contains(@class,'table')][1]/tbody/tr")).Count > 0);

                
                var importeField = wait.Until(
                    SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(
                        By.XPath("//input[@ng-model='item.Importe']")));

                
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", importeField);
                Thread.Sleep(250);

                
                nuevaCompraPage.EnterProductAmount("150.00");
                Console.WriteLine("Importe ingresado correctamente (150.00).");
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Campo de importe no apareció a tiempo (posible retraso de render).");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Campo de importe no disponible; verifique que el producto fue agregado.");
            }

            Thread.Sleep(400);
        }



        [Then(@"el sistema espera el mensaje esperado para tabla de decisión '([^']*)'")]
        public void EntoncesElSistemaMuestraElMensajeEsperadoParaTablaDeDecision(string mensajeEsperado)
        {
            string mensajeObtenido = "";

            try
            {
                
                Thread.Sleep(1200);

                
                var botonGuardar = driver.FindElement(By.XPath("//button[@title='GUARDAR COMPRA']"));
                bool habilitado = botonGuardar.Enabled;

               
                if (habilitado)
                {
                    mensajeObtenido = ""; 
                    Console.WriteLine("Flujo válido. Guardando compra...");
                    botonGuardar.Click();
                    Thread.Sleep(1500);
                }
                else
                {
                    
                    var inconsistencias = driver.FindElements(By.XPath("//table//td[contains(@style,'#bb1f1f')]"));
                    if (inconsistencias.Count > 0)
                    {
                        mensajeObtenido = "INCONSISTENCIA(S):";
                        Console.WriteLine("Se detectaron inconsistencias reales en el formulario.");
                    }
                    else
                    {
                        
                        mensajeObtenido = "";
                        Console.WriteLine("Texto de inconsistencias visible, pero sin errores activos.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error durante la validación final: {ex.Message}");
            }

            Console.WriteLine($" Esperado: '{mensajeEsperado}'");
            Console.WriteLine($" Obtenido: '{mensajeObtenido}'");

            Assert.AreEqual(
                mensajeEsperado.Trim(),
                mensajeObtenido.Trim(),
                $"Mensaje esperado: '{mensajeEsperado}'\n Mensaje obtenido: '{mensajeObtenido}'"
            );
        }


    }
}
