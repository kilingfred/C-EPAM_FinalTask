using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace Base.WebFactories
{
    internal class EdgeFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new EdgeDriver();
    }
}
