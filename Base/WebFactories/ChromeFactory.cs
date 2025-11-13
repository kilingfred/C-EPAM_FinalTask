using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Base.WebFactories
{
    public class ChromeFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new ChromeDriver();
    }
}
