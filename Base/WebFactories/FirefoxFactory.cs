using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.WebFactories
{
    internal class FirefoxFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new FirefoxDriver();
    }
}
