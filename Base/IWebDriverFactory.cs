using OpenQA.Selenium;

namespace Base
{
    public interface IWebDriverFactory
    {
        IWebDriver CreateWebDriver();
    }
}
