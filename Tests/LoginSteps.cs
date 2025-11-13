using Base;
using OpenQA.Selenium;
using PageObjects;
using Reqnroll;

namespace Tests
{
    [Binding]
    public sealed class LoginSteps(LoginPage loginPage)
    {
        private readonly LoginPage loginPage = loginPage;

        [Given(@"I am on login page")]
        public void LoginPageIsOpen()
        {
            _ = this.loginPage.Open();
        }

        [When(@"I enter username '(.*)' and password '(.*)'")]
        public void InputCredentials(string username, string password)
        {
            _ = this.loginPage.inputUsername(username)
                     .inputPassword(password);
        }

        [When(@"I enter valid credentials")]
        public void InputValidCredentials()
        {
            User user = new();
            _ = this.loginPage.inputUsername(user.Username)
                     .inputPassword(user.Password);
        }

        [When(@"I clear inputs")]
        public void ClearInputs()
        {
            _ = this.loginPage.clearUsername();
            _ = this.loginPage.clearPassword();
        }

        [When(@"I clear password input")]
        public void ClearPasswordInput()
        {
            _ = this.loginPage.clearPassword();
        }

        [When(@"I click login without valid input")]
        public void SubmitLoginForm()
        {
            _ = this.loginPage.SubmitFails();
        }

        [Then(@"I should see an 'Username is required' message")]
        public void VerifyUsernameRequiredMessage()
        {
            const string ExpectedMessage = "Epic sadface: Username is required";
            string actualErrorMessage = this.loginPage.GetErrorMessage();
            Assert.AreEqual(ExpectedMessage, actualErrorMessage,
                $"The error message was incorrect. Expected: '{ExpectedMessage}', Actual: '{actualErrorMessage}'");
        }

        [Then(@"I should see an 'Password is required' message")]
        public void VerifyPasswordRequiredMessage()
        {
            string errorMessage = this.loginPage.GetErrorMessage();
            if (errorMessage != "Epic sadface: Password is required")
            {
                throw new NoSuchWindowException("Error message does not match expected value.");
            }
        }

        [Then(@"I should see the dashboard page")]
        public void VerifyDashboardPage()
        {
            DashboardPage page = this.loginPage.SubmitSuccess();
            string titleText = page.GetTitleText();
            if (titleText != "Swag Labs")
            {
                throw new NoSuchWindowException("Dashboard page title does not match expected value.");
            }
        }
    }
}
