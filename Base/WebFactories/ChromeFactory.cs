using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.WebFactories
{
    public class ChromeFactory : IWebDriverFactory
    {
        public IWebDriver CreateWebDriver() => new ChromeDriver();
    }
}
