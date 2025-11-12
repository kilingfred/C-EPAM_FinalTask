using Base;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageObjects
{
    public class DashboardPage
    {
        private readonly IWebDriver driver = DriverSingleton.GetDriver();
        
        private readonly By titleLocator = By.CssSelector(".app_logo");

        private const string DASHBOARD_URL = "https://www.saucedemo.com/inventory.html";

        public IWebElement TitleElement => driver.FindElement(titleLocator);

        public DashboardPage Open()
        {
            driver.Navigate().GoToUrl(DASHBOARD_URL);
            return this;
        }

        public string GetTitleText()
        {
            return TitleElement.Text;
        }
    }
}
