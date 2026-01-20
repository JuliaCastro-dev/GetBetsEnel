using BotEnel.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace BotEnel.Selenium
{
    public class GetDebts
    {
        public void Executar()
        {
            var options = new EdgeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-popup-blocking");

            var downloadPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                "Enel"
            );

            Directory.CreateDirectory(downloadPath);

            // Configurações corretas para Edge
            options.AddUserProfilePreference("download.default_directory", downloadPath);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("download.directory_upgrade", true);
            options.AddUserProfilePreference("safebrowsing.enabled", false); 
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            options.AddUserProfilePreference("download. extensions_to_open", "");
            options.AddUserProfilePreference("plugins.plugins_disabled", new string[] { });

            using var driver = new EdgeDriver(options);

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(40));

            driver.Navigate().GoToUrl("https://www.enel.com.br/pt-saopaulo/servico/social-login.html");

            wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector(".primary.rounded.small")
            )).Click();


            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("email")))
                .SendKeys(EnvironmentConfig.Login);

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("password")))
                .SendKeys(EnvironmentConfig.Password);

            Thread.Sleep(1000);

            var button = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//button[contains(text(), 'Acessar')]")
            ));

            // Scroll até o elemento
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", button);
            Thread.Sleep(500);
            button.Click();

            wait.Until(ExpectedConditions.UrlContains("home"));
            Thread.Sleep(500);

            var buttonDebts = wait.Until(ExpectedConditions.ElementToBeClickable(
               By.XPath("//h4[contains(text(), 'Veja e pague suas contas')]//parent::a")
            ));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", buttonDebts);
            Thread.Sleep(500);
            buttonDebts.Click();
            Thread.Sleep(500);

            wait.Until(ExpectedConditions.ElementExists(By.CssSelector("ul.card-list")));

            // Scroll suave
            ((IJavaScriptExecutor)driver).ExecuteScript("window. scrollTo(0, document.body.scrollHeight/2);");
            Thread.Sleep(1500);

            // Pegar todos os cards e encontrar o correto
            var cards = driver.FindElements(By.CssSelector("ul.card-list li a.enel-card"));

            foreach (var card in cards)
            {
                if (card.GetAttribute("aria-label")?.Contains("Pagamento de débitos") == true)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", card);
                    break;
                }
            }

            wait.Until(ExpectedConditions.ElementExists(
                By.CssSelector("ul.address-list")
            ));

            var debts = driver.FindElements(
                By.CssSelector("ul.address-list > li")
            );

            // acessar contas e baixar o arquivo 

            foreach (var item in debts)
            {
                item.Click();

                wait.Until(ExpectedConditions.ElementToBeClickable(
                   By.CssSelector("div.pay-button > app-enel-button > button")
               )).Click();

                wait.Until(ExpectedConditions.ElementToBeClickable(
                  By.Id("barcode")
                )).Click();

                 var downloadButton = wait.Until(ExpectedConditions.ElementExists(
                    By.CssSelector("div.buttons > div:nth-child(2) > app-enel-button button.rounded.secondary.small.start")
                ));

                // Scroll até o botão
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});",
                    downloadButton 
                );

                Thread.Sleep(500);

                downloadButton.Click();

                Thread.Sleep(10500);

                driver.FindElement(By.CssSelector("#back > button"));

                wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("app-enel-button > button")));

                // pequena espera antes do próximo
                Thread.Sleep(1000);
            }


        }
    }
}
