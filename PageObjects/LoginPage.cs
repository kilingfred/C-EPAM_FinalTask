using Base;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace PageObjects
{
    public class LoginPage
    {
        private readonly IWebDriver driver = DriverSingleton.GetDriver();
        private readonly WebDriverWait wait;

        private static readonly By usenameInputLocator = By.CssSelector("#user-name");
        private static readonly By passwordInputLocator = By.CssSelector("#password");
        private static readonly By submitButtonLocator = By.CssSelector(".submit-button btn_action");
        private static readonly By errorMessageLocator = By.CssSelector(".error-message-container error > h3");


        private const string BASE_URL = "https://www.saucedemo.com";

        public LoginPage()
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public IWebElement UsernameInput => wait.Until(driver => driver.FindElement(usenameInputLocator));

        public IWebElement PasswordInput => wait.Until(driver => driver.FindElement(passwordInputLocator));

        public IWebElement SubmitButton => wait.Until(driver => driver.FindElement(submitButtonLocator));

        public IWebElement? ErrorMessage;

        public LoginPage Open()
        {
            driver.Navigate().GoToUrl(BASE_URL);
            return this;
        }

        public LoginPage inputUsername(string username)
        {
            UsernameInput.SendKeys(username);
            return this;
        }

        public LoginPage inputPassword(string password)
        {
            PasswordInput.SendKeys(password);
            return this;
        }

        public LoginPage SubmitLogin()
        {
            SubmitButton.Click();
            return this;
        }

        public string GetErrorMessage()
        {
            ErrorMessage = wait.Until(ExpectedConditions.ElementIsVisible(errorMessageLocator));
            return ErrorMessage.Text;
        }

        public LoginPage clearInput(IWebElement element)
        {
            element.Click();
            Actions actions = new Actions(driver);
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
            clearInput(UsernameInput);
            return this;
        }

        public LoginPage clearPassword()
        {
            clearInput(PasswordInput);
            return this;
        }
    }
}
