using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace Base.WebFactories
{
    internal class FirefoxFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new FirefoxDriver();
    }
}
