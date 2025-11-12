using Base;
using OpenQA.Selenium;
using PageObjects;
using Reqnroll;

namespace Tests
{
    [Binding]
    public sealed class LoginSteps : Common
    {
        private readonly LoginPage loginPage = new LoginPage();

        [Given(@"I am on the login page")]
        public void LoginPageIsOpen()
        {
            loginPage.Open();
        }

        [When(@"I enter username '(.*)' and password '(.*)'")]
        public void InputCredentials(string username, string password)
        {
            loginPage.inputUsername(username)
                     .inputPassword(password);
        }

        [When(@"I enter valid credentials")]
        public void InputValidCredentials()
        {
            User user = new();
            loginPage.inputUsername(user.Username)
                     .inputPassword(user.Password);
        }

        [When(@"I clear inputs")]
        public void ClearInputs()
        {
            loginPage.clearUsername();
            loginPage.clearPassword();
        }

        [When(@"I clear password input")]
        public void ClearPasswordInput()
        {
            loginPage.clearPassword();
        }

        [When(@"I click login button")]
        public void SubmitLoginForm()
        {
            loginPage.SubmitLogin();
        }

        [Then(@"I should see an 'Username is required message'")]
        public void VerifyUsernameRequiredMessage()
        {
            const string ExpectedMessage = "Epic sadface: Username is required";
            string actualErrorMessage = loginPage.GetErrorMessage();
            Assert.AreEqual(ExpectedMessage, actualErrorMessage,
                $"The error message was incorrect. Expected: '{ExpectedMessage}', Actual: '{actualErrorMessage}'");
        }

        [Then(@"I should see a 'Password is required message'")]
        public void VerifyPasswordRequiredMessage()
        {
            string errorMessage = loginPage.GetErrorMessage();
            if (errorMessage != "Epic sadface: Password is required")
            {
                throw new Exception("Error message does not match expected value.");
            }
        }

        [Then(@"I should see the dashboard page")]
        public void VerifyDashboardPage()
        {
            DashboardPage dashboardPage = new DashboardPage();
            dashboardPage.Open();
            string titleText = dashboardPage.GetTitleText();
            if (titleText != "Swag Labs")
            {
                throw new Exception("Dashboard page title does not match expected value.");
            }
        }
    }
}
