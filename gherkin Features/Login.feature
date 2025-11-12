Feature: Login
  In order to access the app
  As a valid user
  I want to login and see the dashboard

  Scenario Outline: Successful login
    Given I am on the login page
    When I login with "<username>" and "<password>"
    Then I should see the dashboard

    Examples:
      | username | password |
      | user1    | pass1    |
      | user2    | pass2    |