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

        // =====================================================
        // MÉTODOS AUXILIARES
        // =====================================================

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
            return ""; // flujo normal (sin inconsistencias)
        }

        // =====================================================
        // ACCIONES
        // =====================================================

        private void CompletarCamposIncompletos()
        {
            EsperarCarga();
            nuevaCompraPage.SelectTypeDocument("Factura Electrónica");
            Thread.Sleep(400);
            nuevaCompraPage.EnterSupplierDocument("20538995364");
            // No se completan todos los campos
            Console.WriteLine("⚠️ Campos parcialmente completados (flujo incompleto).");
        }

        private void CompletarCamposValidos()
        {
            EsperarCarga();

            // Asegura el tipo de documento
            nuevaCompraPage.SelectTypeDocument("Factura Electrónica");
            EsperarCarga();

            try
            {
                // Busca y completa el campo de RUC o DNI del proveedor
                var campoRuc = driver.FindElements(By.XPath("//input[contains(@placeholder,'RUC') or contains(@placeholder,'DNI')]"))
                                     .FirstOrDefault();

                if (campoRuc != null)
                {
                    campoRuc.Clear();
                    campoRuc.SendKeys("20538995364");
                    Thread.Sleep(500);
                    campoRuc.SendKeys(Keys.Enter); // fuerza la búsqueda automática
                    Thread.Sleep(2000);
                    campoRuc.SendKeys(Keys.Tab);   // asegura que pierda el foco
                    Thread.Sleep(800);
                    Console.WriteLine("✅ RUC ingresado e identificado correctamente.");
                }
                else
                {
                    Console.WriteLine("⚠️ No se encontró campo visible para el RUC o DNI.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al escribir RUC: {ex.Message}");
            }

            // Completa el resto de campos requeridos
            nuevaCompraPage.EnterSeries("F164");
            nuevaCompraPage.EnterDocumentNumber("04621579");
            EsperarCarga();

            // Selecciona un producto
            nuevaCompraPage.SelectProductByKeyword("adap");
            Thread.Sleep(1200);
            nuevaCompraPage.EnterProductAmount("150.00");
            EsperarCarga();

            // Asegura que el tipo de documento no se haya cambiado (evita que vuelva a Boleta)
            nuevaCompraPage.SelectTypeDocument("Factura Electrónica");

            // Click en Guardar si está habilitado
            var botonGuardar = driver.FindElement(By.XPath("//button[@title='GUARDAR COMPRA']"));
            if (botonGuardar.Enabled)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", botonGuardar);
                Thread.Sleep(500);
                botonGuardar.Click();
                Console.WriteLine("💾 Click en 'Guardar Compra' ejecutado correctamente.");
            }
            else
            {
                Console.WriteLine("⚠️ El botón 'Guardar Compra' está deshabilitado, no se hará click.");
            }

            EsperarCarga();
            Console.WriteLine("✅ Todos los campos válidos completados correctamente.");
        }

        private void IntentarGuardarCompra()
        {
            EsperarCarga();
            var botonGuardar = driver.FindElement(By.XPath("//button[@title='GUARDAR COMPRA']"));

            if (botonGuardar.Enabled)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", botonGuardar);
                Thread.Sleep(500);
                botonGuardar.Click();
                Console.WriteLine("💾 Click en 'Guardar Compra' ejecutado correctamente.");

                // 🔥 Espera a que el modal tipo SweetAlert desaparezca antes de continuar
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                try
                {
                    wait.Until(d => !d.FindElements(By.CssSelector(".swal-overlay--show-modal")).Any());
                    Console.WriteLine("✅ Modal de confirmación cerrado, flujo completado.");
                }
                catch
                {
                    Console.WriteLine("⚠️ El modal de confirmación no apareció o no se cerró correctamente.");
                }
            }
            else
            {
                Console.WriteLine("⚠️ Botón 'Guardar Compra' deshabilitado, no se intentará clic.");
            }
        }



        // =====================================================
        // PASOS DE FEATURE
        // =====================================================

        [When(@"el flujo se encuentra en el estado '([^']*)'")]
        public void CuandoElFlujoSeEncuentraEnElEstado(string estadoInicial)
        {
            Console.WriteLine($"📘 Estado inicial: {estadoInicial}");
            EsperarCarga();

            if (estadoInicial == "Creada")
            {
                Console.WriteLine("🆕 Formulario de compra vacío (Creada).");
            }
            else if (estadoInicial == "Incompleta")
            {
                CompletarCamposIncompletos();
                Console.WriteLine("⚠️ Compra en estado Incompleta (faltan campos).");
            }
        }

        [When(@"el usuario ejecuta la acción '([^']*)'")]
        public void CuandoElUsuarioEjecutaLaAccion(string accion)
        {
            Console.WriteLine($"⚙️ Acción: {accion}");
            EsperarCarga();

            switch (accion)
            {
                case "Rellenar algunos campos incompletos":
                    CompletarCamposIncompletos();
                    // No se presiona guardar
                    break;

                case "Completar todos los campos válidos":
                    CompletarCamposValidos();
                    IntentarGuardarCompra(); // Solo si todo está listo
                    break;

                default:
                    Console.WriteLine("⚠️ Acción no reconocida.");
                    break;
            }
        }

        [Then(@"el sistema debería mostrar el resultado '([^']*)'")]
        public void EntoncesElSistemaDeberiaMostrarElResultado(string resultadoEsperado)
        {
            EsperarCarga();

            string resultadoObtenido = DetectarResultado();
            Console.WriteLine($"🔹 Esperado: '{resultadoEsperado}'");
            Console.WriteLine($"🔎 Obtenido: '{resultadoObtenido}'");

            Assert.AreEqual(
                resultadoEsperado.Trim(),
                resultadoObtenido.Trim(),
                $"❌ Resultado incorrecto: esperado '{resultadoEsperado}' pero se obtuvo '{resultadoObtenido}'"
            );
        }
    }
}
