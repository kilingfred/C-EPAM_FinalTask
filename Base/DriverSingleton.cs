using Base.WebFactories;
using OpenQA.Selenium;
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
                "ie" => new InternetExplorerFactory(),
                "safari" => new SafariFactory(),
                _ => throw new ArgumentException($"Unsupported browser: {browser}"),
            };
        }

        public static IWebDriver CreateNewDriver()
        {
            IWebDriver newDriver = GetFactory(browser).CreateWebDriver();

            newDriver.Manage().Window.Maximize();
            newDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            return newDriver;
        }

        public static void CloseDriver(IWebDriver? driverToQuit)
        {
            driverToQuit?.Quit();
        }
    }
}
