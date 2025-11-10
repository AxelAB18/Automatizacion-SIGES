using AutomatizacionPOM.Pages.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace AutomatizacionPOM.Pages
{
    public class NuevaVentaPage
    {
        private readonly IWebDriver driver;
        private readonly Utilities utilities;

        public NuevaVentaPage(IWebDriver driver)
        {
            this.driver = driver;
            utilities = new Utilities(driver);
        }

     
        public static readonly By TypeDocumentField = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[6]/selector-comprobante/div/ng-form/div[1]/div/span/span[1]/span/span[1]");
        public static readonly By OptionBoleta = By.XPath("//li[contains(text(),'BOLETA DE VENTA ELECTRONICA')]");
        public static readonly By OptionFactura = By.XPath("//li[contains(text(),'FACTURA ELECTRONICA')]");

     
        public static readonly By CustomerInput = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/selector-actor-comercial/ng-form/div/div/div[1]/input");

        
        public static readonly By ConceptSelector = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[1]/div/div/registrador-detalles/div/div[1]/selector-concepto-comercial/ng-form/div/div[3]/div/div/span/span[1]/span");
        public static readonly By ConceptInput = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[1]/div/div/registrador-detalles/div/div[1]/selector-concepto-comercial/ng-form/div/div[3]/div/div/span[2]/span/span[1]/input");
        public static readonly By ConceptOption = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[1]/div/div/registrador-detalles/div/div[1]/selector-concepto-comercial/ng-form/div/div[3]/div/div/span[2]/span/span[2]/ul/li[11]");
        public static readonly By ProductAmount = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[1]/div/div/registrador-detalles/div/div[2]/table/tbody[1]/tr/td[12]/input");

        
        public static readonly By PagoContado = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/div[1]/div[1]/input");

       
        public static readonly By MedioPagoEF = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[2]/div/input");
        public static readonly By MedioPagoTCRE = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[1]/div/div/div/div/label[4]");
        public static readonly By MedioPagoDEPCU = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[1]/div/div/div/div/label[1]");

       
        public static readonly By BankSelector = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[5]/div/span[1]/span[1]/span/span[1]");
        public static readonly By BankOptionBCP = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[5]/div/span[3]/span/span[2]/ul/li[3]");

        public static readonly By PaymentInfo = By.XPath("/html/body/div[1]/div/section/div/div/div[1]/form/div[2]/facturacion-venta/form/div/div[2]/div/div[8]/editor-pago/div/div/div/div/editor-traza-pago/div/div[5]/div/textarea");

        
        public static readonly By SaveSaleButton = By.XPath("//button[contains(.,'GUARDAR VENTA')]");

    

        public void SelectDocumentType(string tipo)
        {
            utilities.ClickButton(TypeDocumentField);
            Thread.Sleep(800);
            if (tipo.ToUpper().Contains("BOLETA"))
                utilities.ClickButton(OptionBoleta);
            else
                utilities.ClickButton(OptionFactura);
            Thread.Sleep(1000);
        }

        public void EnterCustomerDocument(string doc)
        {
            utilities.ClearAndEnterText(CustomerInput, doc);
            utilities.Enter(CustomerInput);
            Thread.Sleep(1000);
        }

        public void SelectProductByKeyword(string keyword)
        {
            utilities.ClickButton(ConceptSelector);
            utilities.ClearAndEnterText(ConceptInput, keyword);
            Thread.Sleep(1500);
            utilities.ClickButton(ConceptOption);
            Thread.Sleep(1000);
        }

        public void EnterProductAmount(string amount)
        {
            utilities.ClearAndEnterText(ProductAmount, amount);
            Thread.Sleep(500);
        }

        public void SelectPaymentType(string tipo)
        {
            if (tipo.ToUpper().Contains("CO"))
                utilities.ClickButton(PagoContado);
            Thread.Sleep(500);
        }

        public void SelectMedioPago(string medio)
        {
            if (medio == "EF")
                utilities.ClickButton(MedioPagoEF);
            else if (medio == "TCRE")
                utilities.ClickButton(MedioPagoTCRE);
            else if (medio == "DEPCU")
                utilities.ClickButton(MedioPagoDEPCU);
            Thread.Sleep(1000);
        }

        public void EnterPaymentValue(string value)
        {
            utilities.ClearAndEnterText(MedioPagoEF, value);
            Thread.Sleep(500);
        }

        public void SelectBank(string banco)
        {
            utilities.ClickButton(BankSelector);
            Thread.Sleep(500);
            utilities.ClickButton(BankOptionBCP);
            Thread.Sleep(1000);
        }

        public void EnterPaymentInfo(string info)
        {
            utilities.ClearAndEnterText(PaymentInfo, info);
            Thread.Sleep(500);
        }

        public void SaveSale()
        {
            utilities.ClickButton(SaveSaleButton);
            Thread.Sleep(2000);
        }
    }
}
