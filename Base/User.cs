using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public class User
    {
        private string username = string.Empty;
        private string password = string.Empty;

        public string Username { get => this.username; set => this.password = value; }
        public string Password { get => this.password; set=> this.password = value; }

        public User()
        {
            Username = "standart_user";
            Password = "secret_sauce";
        }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public User(string username) : this()
        {
            Username = username;
        }
    }
}
