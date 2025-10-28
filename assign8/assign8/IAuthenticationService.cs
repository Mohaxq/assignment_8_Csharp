using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign8
{
    internal interface IAuthenticationService
    {
        //interface with two methods: AuthenticateUser and AuthorizeUser
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, char role);
    }
}
