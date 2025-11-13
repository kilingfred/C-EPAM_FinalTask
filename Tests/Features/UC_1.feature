Feature: User Login Without Credentials
	Scenario: Clear inputs after entering any credentials
		Given I am on login page
		When I enter username <username>  and password <password>
		And I clear inputs
		And I click login without valid input
		Then I should see an 'Username is required' message

        Examples:
  | username                | password      |
  | problem_user            | secret_sauce  |
  | locked_out_user         | secret_sauce  |
  | perfomance_glitch_user | secret_sauce  |
  | error_user              | secret_sauce  |
  | visual_user             | secret_sauce  |
  | standard_user           | secret_sauce  |