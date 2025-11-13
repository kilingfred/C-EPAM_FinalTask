using OpenQA.Selenium;

namespace PageObjects
{
    public class DashboardPage(IWebDriver driver)
    {
        private readonly IWebDriver driver = driver;

        private readonly By titleLocator = By.CssSelector(".app_logo");

        private const string DASHBOARD_URL = "https://www.saucedemo.com/inventory.html";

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
