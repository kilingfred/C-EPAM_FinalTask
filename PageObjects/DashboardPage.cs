using Base;
using OpenQA.Selenium;
using Serilog;

namespace PageObjects
{
    public class DashboardPage
    {
        private readonly IWebDriver driver;

        private readonly By titleLocator = By.CssSelector(".app_logo");

        private const string DASHBOARD_URL = "https://www.saucedemo.com/inventory.html";

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
            //Log.Logger = LoggerUtil.GetLogger();
        }
        public IWebElement TitleElement => this.driver.FindElement(this.titleLocator);

        public DashboardPage Open()
        {
            this.driver.Navigate().GoToUrl(DASHBOARD_URL);
            return this;
        }

        public string GetTitleText()
        {
            return this.TitleElement.Text;
        }
    }
}
