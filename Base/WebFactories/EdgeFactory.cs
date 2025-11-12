using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.WebFactories
{
    internal class EdgeFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new EdgeDriver();
    }
}
