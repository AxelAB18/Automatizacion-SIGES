using AutomatizacionPOM.Pages.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;

namespace AutomatizacionPOM.Pages
{
    public class NuevaCompraPage
    {
        private readonly IWebDriver driver;
        private readonly Utilities utilities;

        public NuevaCompraPage(IWebDriver driver)
        {
            this.driver = driver;
            utilities = new Utilities(driver);
        }

       
        public static readonly By selCustomerSelect = By.XPath("//body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[1]/selector-actor-comercial/ng-form/div/div/div[1]/input");

      
        public static readonly By TypeDocumentField = By.XPath("//body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[3]/span/span[1]/span");
        public static readonly By OptionFactura = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[3]/span[2]/span/span[2]/ul/li[2]");
        public static readonly By OptionBoleta = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[3]/span[2]/span/span[2]/ul/li[3]");

       
        public static readonly By selSeriesSelection = By.XPath("//body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[5]/input");
        public static readonly By selNummberDocumentSelection = By.XPath("//body/div[1]/div/section/div/div/div/form/div[1]/div[1]/div[2]/div/div[6]/input");

        
        public static readonly By ConceptContainer = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/div[1]");
        public static readonly By ConceptInput = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/input[1]");
        public static readonly By ProductSuggestion = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/ul/li/div[3]/span");
        public static readonly By productAmount = By.XPath("//body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[4]/table[1]/tbody[1]/tr/td[11]/input");

        
        public static readonly By SaveBuyButton = By.XPath("//body/div[1]/div/section/div/div/div/div[2]/div/button");

       
        public static readonly By PagoContado = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[3]/editor-pago-compra/div/div/div/div/div[1]/div[1]/input");
        public static readonly By PagoCredito = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[3]/editor-pago-compra/div/div/div/div/div[1]/div[2]/input");
        public static readonly By PagoCuota = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[3]/editor-pago-compra/div/div/div/div/div[1]/div[3]/input");

    
        public static readonly By TipoCompraExonerada = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[4]/div/div[2]/div[1]/div/input");
        public static readonly By TipoCompraG = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[4]/div/div[2]/div[2]/div/input[1]");
        public static readonly By TipoCompraNG = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[4]/div/div[2]/div[2]/div/input[2]");
        public static readonly By TipoCompraGNG = By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[1]/div[4]/div/div[2]/div[2]/div/input[3]");

       
        public void EnterSupplierDocument(string doc)
        {
            utilities.ClearAndEnterText(selCustomerSelect, doc);
            utilities.Enter(selCustomerSelect);
        }

    
        public void SelectTypeDocument(string tipo)
        {
            utilities.ClickButton(TypeDocumentField);
            Thread.Sleep(500);

            if (tipo.ToUpper().Contains("FACTURA"))
                utilities.ClickButton(OptionFactura);
            else if (tipo.ToUpper().Contains("BOLETA"))
                utilities.ClickButton(OptionBoleta);

            Thread.Sleep(500);
        }

       
        public void EnterSeries(string serie)
        {
            utilities.ClearAndEnterText(selSeriesSelection, serie);
        }

        public void EnterDocumentNumber(string num)
        {
            utilities.ClearAndEnterText(selNummberDocumentSelection, num);
        }

        
        public void SelectProductByKeyword(string keyword)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            
            var conceptField = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/div[1]")));
            conceptField.Click();
            Thread.Sleep(400);

           
            var inputConcept = wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/input[1]")));
            inputConcept.Clear();
            inputConcept.SendKeys(keyword);

           
            Thread.Sleep(2000);

            
            var firstOption = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("/html/body/div[1]/div/section/div/div/div/form/div[2]/div[1]/div/div[3]/selector-concepto-comercial/ng-form/div/div[4]/div/div/ul/li/div[6]/span")));

           
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", firstOption);
            Thread.Sleep(400);

            
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", firstOption);

            Thread.Sleep(1000); 
        }



        
        public void EnterProductAmount(string amount)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            
            wait.Until(drv => drv.FindElements(By.XPath("//input[@ng-model='item.Importe']")).Count > 0);
            var importeField = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//input[@ng-model='item.Importe']")));

            
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus(); arguments[0].select();", importeField);
            Thread.Sleep(300);

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].value = arguments[1];", importeField, amount);
            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true })); " +
                "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
                importeField);

            Thread.Sleep(800);
        }



       
        public void SelectPurchaseType(string tipo)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            string xpath = tipo switch
            {
                "Exonerado IGV" => "//input[@type='radio' and (@ng-value='1' or @value='1')]",
                "G" => "//input[@type='radio' and (@ng-value='2' or @value='2')]",
                "NG" => "//input[@type='radio' and (@ng-value='3' or @value='3')]",
                "GNG" => "//input[@type='radio' and (@ng-value='4' or @value='4')]",
                _ => throw new ArgumentException("Tipo de compra no reconocido: " + tipo)
            };

           
            var radio = wait.Until(ExpectedConditions.ElementExists(By.XPath(xpath)));

           
            bool isChecked = (bool)((IJavaScriptExecutor)driver)
                .ExecuteScript("return arguments[0].checked;", radio);

            if (isChecked)
            {
                Console.WriteLine($"Tipo de compra '{tipo}' ya estaba seleccionado. Se omite el clic.");
                return;
            }

    
    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", radio);
            Thread.Sleep(300);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", radio);

            Console.WriteLine($"Tipo de compra cambiado a '{tipo}'.");
            Thread.Sleep(500);
        }



        
        public void SavePurchase()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(25));

            
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("/html/body/div[1]/div/section/div/div/div/div[2]/div/button")));

            
            wait.Until(drv =>
            {
                var btn = drv.FindElement(By.XPath("/html/body/div[1]/div/section/div/div/div/div[2]/div/button"));
                return btn.Enabled && btn.Displayed;
            });

            
            var saveButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("/html/body/div[1]/div/section/div/div/div/div[2]/div/button")));

            
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", saveButton);
            Thread.Sleep(400);

           
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", saveButton);
            Console.WriteLine("Se hizo clic correctamente en el botón 'Guardar Compra'.");

            
            try
            {
                wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//*[contains(text(),'Compra') and (contains(text(),'guardada') or contains(text(),'registrada') or contains(text(),'éxito'))]")));
                Console.WriteLine("Compra registrada correctamente.");
            }
            catch
            {
                Console.WriteLine("No se detectó el mensaje de confirmación, pero se ejecutó el clic en Guardar.");
            }
        }


    }
}
