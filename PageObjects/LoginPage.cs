using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace PageObjects
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private static readonly By usenameInputLocator = By.CssSelector("#user-name");
        private static readonly By passwordInputLocator = By.CssSelector("#password");
        private static readonly By submitButtonLocator = By.CssSelector("#login-button");
        private static readonly By errorMessageLocator = By.CssSelector(".error-message-container > h3");


        private const string BASE_URL = "https://www.saucedemo.com";

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(this.driver, TimeSpan.FromSeconds(5));
        }

        public IWebElement UsernameInput => this.wait.Until(driver => driver.FindElement(usenameInputLocator));

        public IWebElement PasswordInput => this.wait.Until(driver => driver.FindElement(passwordInputLocator));

        public IWebElement SubmitButton => this.wait.Until(driver => driver.FindElement(submitButtonLocator));

        public LoginPage Open()
        {
            this.driver.Navigate().GoToUrl(BASE_URL);
            return this;
        }

        public LoginPage inputUsername(string username)
        {
            this.UsernameInput.SendKeys(username);
            return this;
        }

        public LoginPage inputPassword(string password)
        {
            this.PasswordInput.SendKeys(password);
            return this;
        }

        public LoginPage SubmitFails()
        {
            this.SubmitButton.Click();
            return this;
        }

        public DashboardPage SubmitSuccess()
        {
            this.SubmitButton.Click();
            return new DashboardPage(this.driver);
        }

        public string GetErrorMessage()
        {
            IWebElement ErrorMessage = this.wait.Until(ExpectedConditions.ElementIsVisible(errorMessageLocator));
            return ErrorMessage.Text;
        }

        public LoginPage clearInput(IWebElement element)
        {
            element.Click();
            Actions actions = new Actions(this.driver);
            actions.
                KeyDown(Keys.Control).
                SendKeys("a").
                KeyUp(Keys.Control).
                SendKeys(Keys.Backspace).
                Build().
                Perform();
            return this;
        }

        public LoginPage clearUsername()
        {
            _ = this.clearInput(this.UsernameInput);
            return this;
        }

        public LoginPage clearPassword()
        {
            _ = this.clearInput(this.PasswordInput);
            return this;
        }
    }
}
