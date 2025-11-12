using Base.WebFactories;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System.Configuration;


namespace Base
{
    public class DriverSingleton
    {
        private static readonly string browser = ConfigurationManager.AppSettings["browser"] ?? "chrome";

        private DriverSingleton() 
        {
            
        }

        public static IWebDriverFactory GetFactory(string browser)
        {
            return browser switch
            {
                "chrome" => new ChromeFactory(),
                "firefox" => new FirefoxFactory(),
                "edge" => new EdgeFactory(),
                _ => throw new ArgumentException($"Unsupported browser: {browser}"),
            };
        }

        public static IWebDriver GetDriver() 
        {
            IWebDriverFactory factory = GetFactory(browser);

            // Create the driver instance
            IWebDriver newDriver = factory.CreateWebDriver();

            // Apply standard configurations
            newDriver.Manage().Window.Maximize();
            newDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);

            return newDriver;
        }
    }
}
