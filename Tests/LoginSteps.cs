using Base;
using FluentAssertions;
using PageObjects;
using Reqnroll;
using Serilog;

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
            Log.Information("Opening login page.");
        }

        [When(@"I enter username (.*) and password (.*)")]
        public void InputCredentials(string username, string password)
        {
            _ = this.loginPage.inputUsername(username)
                     .inputPassword(password);
            Log.Information("Entering username and password.");
        }

        [When(@"I enter valid credentials")]
        public void InputValidCredentials()
        {
            User user = new();
            _ = this.loginPage.inputUsername(user.Username)
                     .inputPassword(user.Password);
            Log.Information("Entering valid username and password.");
        }

        [When(@"I clear inputs")]
        public void ClearInputs()
        {
            _ = this.loginPage.clearUsername();
            _ = this.loginPage.clearPassword();
            Log.Warning("Username and password inputs cleared.");
        }

        [When(@"I clear password input")]
        public void ClearPasswordInput()
        {
            _ = this.loginPage.clearPassword();
            Log.Warning("Password input cleared.");
        }

        [When(@"I click login without valid input")]
        public void SubmitLoginForm()
        {
            _ = this.loginPage.SubmitFails();
            Log.Information("Submitting login form without valid input.");
        }

        [Then(@"I should see an 'Username is required' message")]
        public void VerifyUsernameRequiredMessage()
        {
            const string ExpectedMessage = "Epic sadface: Username is required";
            string actualErrorMessage = this.loginPage.GetErrorMessage();
            _ = actualErrorMessage.Should().Be(ExpectedMessage,
                because: $"The error message was incorrect. Expected: '{ExpectedMessage}', Actual: '{actualErrorMessage}'");
        }

        [Then(@"I should see an 'Password is required' message")]
        public void VerifyPasswordRequiredMessage()
        {
            const string ExpectedMessage = "Epic sadface: Password is required";
            string errorMessage = this.loginPage.GetErrorMessage();
            _ = errorMessage.Should().Be(ExpectedMessage,
                because: $"The error message was incorrect. Expected: '{ExpectedMessage}', Actual: '{errorMessage}'");
        }

        [Then(@"I should see the dashboard page")]
        public void VerifyDashboardPage()
        {
            DashboardPage page = this.loginPage.SubmitSuccess();
            string titleText = page.GetTitleText();
            _ = titleText.Should().Be("Swag Labs",
                because: $"The dashboard page title was incorrect. Expected: 'Swag Labs', Actual: '{titleText}'");
        }
    }
}
