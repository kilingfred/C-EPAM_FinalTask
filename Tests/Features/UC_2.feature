Feature: User Login Without Password
	Scenario: Clear password inputs after entering valid credentials
		Given I am on login page
		When I enter valid credentials
		And I clear password input
		And I click login without valid input
		Then I should see an 'Password is required' message