namespace Base
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public User()
        {
            this.Username = "standard_user";
            this.Password = "secret_sauce";
        }

        public User(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        public User(string username) : this()
        {
            this.Username = username;
        }
    }
}
