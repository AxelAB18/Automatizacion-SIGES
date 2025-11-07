using AutomatizacionPOM.Pages;
using OpenQA.Selenium;
using Reqnroll;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class NuevaCompraStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaCompraPage newCompra;

        public NuevaCompraStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            this.newCompra = new NuevaCompraPage(driver);
        }

        // 1️⃣ Tipo de documento
        [When("selecciona tipo de documento {string}")]
        public void WhenSeleccionaTipoDeDocumento(string tipoVisible)
        {
            newCompra.SelectTypeDocument(tipoVisible);

            // Ingreso del proveedor según tipo de documento
            if (tipoVisible.ToUpper().Contains("FACTURA"))
                newCompra.EnterSupplierDocument("20552103816"); // RUC
            else
                newCompra.EnterSupplierDocument("76018810"); // DNI
        }

        // 2️⃣ Serie
        [When("define cantidad de serie {string}")]
        public void WhenDefineCantidadDeSerie(string serie)
        {
            newCompra.EnterSeries(serie);
        }

        // 3️⃣ Número de documento
        [When("define cantidad de número de documento {string}")]
        public void WhenDefineCantidadDeNumeroDeDocumento(string numero)
        {
            newCompra.EnterDocumentNumber(numero);
        }

        // 4️⃣ Concepto de producto
        [When("selecciona concepto de producto {string}")]
        public void WhenSeleccionaConceptoDeProducto(string keyword)
        {
            newCompra.SelectProductByKeyword(keyword);
        }

        // 5️⃣ Cantidad de producto
        [When("ingresa cantidad de producto {string}")]
        public void WhenIngresaCantidadDeProducto(string cantidad)
        {
            newCompra.EnterProductAmount(cantidad);
        }

        // 7️⃣ Tipo de compra (Exonerado IGV / G / NG / GNG)
        [When("selecciona tipo de compra ExoneradoIGV={string}, G={string}, NG={string}, GNG={string}")]
        public void WhenSeleccionaTipoDeCompraExoneradoIGVGNG(string exon, string g, string ng, string gng)
        {
            if (exon == "V") newCompra.SelectPurchaseType("Exonerado IGV");
            else if (g == "V") newCompra.SelectPurchaseType("G");
            else if (ng == "V") newCompra.SelectPurchaseType("NG");
            else if (gng == "V") newCompra.SelectPurchaseType("GNG");
        }

        // 8️⃣ Guardado final
        [Then("la compra se guarda correctamente")]
        public void ThenLaCompraSeGuardaCorrectamente()
        {
            newCompra.SavePurchase();
            Thread.Sleep(2000);
        }
    }
}
