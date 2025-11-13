using Base;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using Serilog;

namespace Tests
{
    [Binding]
    public class Common(IObjectContainer objectContainer)
    {
        private IWebDriver? _driver;
        private readonly IObjectContainer _objectContainer = objectContainer;

        [BeforeScenario]
        public void Setup()
        {
            Log.Logger = LoggerUtil.GetLogger();
            this._driver = DriverSingleton.CreateNewDriver();
            this._objectContainer.RegisterInstanceAs(this._driver);
        }

        [AfterScenario]
        public void Teardown()
        {
            Log.CloseAndFlush();
            if (this._driver != null)
            {
                DriverSingleton.CloseDriver(this._driver);
                this._driver = null;
            }
        }
    }
}
