Feature: User Login Without Password
	Scenario: Clear password inputs after entering any credentials
		Given I am on login page
		When I enter username <username>  and password <password>
		And I clear password input
		And I click login without valid input
		Then I should see an 'Password is required' message



           Examples:
  | username                | password      |
  | problem_user            | secret_sauce  |
  | locked_out_user         | secret_sauce  |
  | perfomance_glitch_user | secret_sauce  |
  | error_user              | secret_sauce  |
  | visual_user             | secret_sauce  |
     | standard_user           | secret_sauce  |