Feature: User Login Without Credentials
	Scenario: Clear inputs after entering valid credentials
		Given I am on login page
		When I enter valid credentials
		And I clear inputs
		And I click login without valid input
		Then I should see an 'Username is required' message