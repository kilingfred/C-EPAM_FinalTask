Feature: User Login Successfully
	Scenario: Input valid credentials and login
		Given I am on login page
		When I enter valid credentials
		Then I should see the dashboard page