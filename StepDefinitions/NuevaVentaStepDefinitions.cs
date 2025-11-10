using AutomatizacionPOM.Pages;
using OpenQA.Selenium;
using Reqnroll;
using System.Threading;

namespace AutomatizacionPOM.StepDefinitions
{
    [Binding]
    public class NuevaVentaStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly NuevaVentaPage nuevaVenta;

        public NuevaVentaStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            nuevaVenta = new NuevaVentaPage(driver);
        }

        [When("selecciona tipo de documento de venta {string}")]
        public void WhenSeleccionaTipoDeDocumentoVenta(string tipo)
        {
            nuevaVenta.SelectDocumentType(tipo);
        }


        [When("selecciona concepto de producto de venta {string}")]
        public void WhenSeleccionaConceptoDeProducto(string producto)
        {
            nuevaVenta.SelectProductByKeyword(producto);
        }

        [When("ingresa importe de producto {string}")]
        public void WhenIngresaImporteDeProducto(string importe)
        {
            nuevaVenta.EnterProductAmount(importe);
        }

        [When("ingresa cliente con DNI {string}")]
        public void WhenIngresaClienteConDNI(string dni)
        {
            nuevaVenta.EnterCustomerDocument(dni);
        }

        [When("ingresa cliente con RUC {string}")]
        public void WhenIngresaClienteConRUC(string ruc)
        {
            nuevaVenta.EnterCustomerDocument(ruc);
        }

        [When("selecciona tipo del pago de venta {string}")]
        public void WhenSeleccionaTipoDePago(string tipoPago)
        {
            nuevaVenta.SelectPaymentType(tipoPago);
        }

        [When("selecciona medio de pago {string}")]
        public void WhenSeleccionaMedioDePago(string medio)
        {
            nuevaVenta.SelectMedioPago(medio);
        }

        [When("agrega valor entregado {string}")]
        public void WhenAgregaValorEntregado(string valor)
        {
            nuevaVenta.EnterPaymentValue(valor);
        }

        [When("selecciona banco {string}")]
        public void WhenSeleccionaBanco(string banco)
        {
            nuevaVenta.SelectBank(banco);
        }

        [When("agrega información de pago {string}")]
        public void WhenAgregaInformacionDePago(string info)
        {
            nuevaVenta.EnterPaymentInfo(info);
        }

        [Then("la venta se guarda correctamente")]
        public void ThenLaVentaSeGuardaCorrectamente()
        {
            nuevaVenta.SaveSale();
            Thread.Sleep(2000);
        }
    }
}
