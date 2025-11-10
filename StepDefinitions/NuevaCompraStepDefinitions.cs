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

        
        [When("selecciona tipo de documento {string}")]
        public void WhenSeleccionaTipoDeDocumento(string tipoVisible)
        {
            newCompra.SelectTypeDocument(tipoVisible);

            
            if (tipoVisible.ToUpper().Contains("FACTURA"))
                newCompra.EnterSupplierDocument("20552103816"); 
            else
                newCompra.EnterSupplierDocument("76018810"); 
        }

       
        [When("define cantidad de serie {string}")]
        public void WhenDefineCantidadDeSerie(string serie)
        {
            newCompra.EnterSeries(serie);
        }

       
        [When("define cantidad de número de documento {string}")]
        public void WhenDefineCantidadDeNumeroDeDocumento(string numero)
        {
            newCompra.EnterDocumentNumber(numero);
        }

       
        [When("selecciona concepto de producto {string}")]
        public void WhenSeleccionaConceptoDeProducto(string keyword)
        {
            newCompra.SelectProductByKeyword(keyword);
        }

       
        [When("ingresa cantidad de producto {string}")]
        public void WhenIngresaCantidadDeProducto(string cantidad)
        {
            newCompra.EnterProductAmount(cantidad);
        }

        
        [When("selecciona tipo de compra ExoneradoIGV={string}, G={string}, NG={string}, GNG={string}")]
        public void WhenSeleccionaTipoDeCompraExoneradoIGVGNG(string exon, string g, string ng, string gng)
        {
            if (exon == "V") newCompra.SelectPurchaseType("Exonerado IGV");
            else if (g == "V") newCompra.SelectPurchaseType("G");
            else if (ng == "V") newCompra.SelectPurchaseType("NG");
            else if (gng == "V") newCompra.SelectPurchaseType("GNG");
        }

       
        [Then("la compra se guarda correctamente")]
        public void ThenLaCompraSeGuardaCorrectamente()
        {
            newCompra.SavePurchase();
            Thread.Sleep(2000);
        }
    }
}
