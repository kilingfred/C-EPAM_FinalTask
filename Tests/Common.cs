using Base;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests
{
    [Binding]
    public class Common
    {
        private IWebDriver driver;

        [BeforeScenario]
        public void Setup() => driver = DriverSingleton.GetDriver();

        [AfterScenario]
        public static void Teardown()
        {
            driver.Quit();
            driver = null;
        }
    }
}
