using OpenQA.Selenium;
using OpenQA.Selenium.IE;

namespace Base.WebFactories;
internal class InternetExplorerFactory : IWebDriverFactory
{
    public IWebDriver CreateWebDriver() => new InternetExplorerDriver();
}
