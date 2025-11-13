using OpenQA.Selenium;
using OpenQA.Selenium.Safari;

namespace Base.WebFactories;
internal class SafariFactory : IWebDriverFactory
{
    public IWebDriver CreateWebDriver() => new SafariDriver();
}
