using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign8
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        string use, pas;
        char role;
        public BasicAuthenticationService(string user,string pass) {
            use = user;
            pas = pass;
        }
        public BasicAuthenticationService(string user,char rol) {
            use = user;
            role = rol;
        }
        public BasicAuthenticationService(string user,char rol,string pass) {
            use = user;
            role = rol;
            pas = pass;
        }
        public bool AuthenticateUser(string username, string password)
        {
            return username == use && password == pas;
        }

        public bool AuthorizeUser(string username, char rol)
        {
            return username == use && role == rol;
        }
    }
}
