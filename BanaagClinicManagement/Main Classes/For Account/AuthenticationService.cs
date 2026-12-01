using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.Main_Classes.For_Account
{
    public class AuthenticationService : IAuthenticationService
    {   
        Account account;

        public bool authenticate(string username, string password)
        {
            account = new Account(username, password);

            // Implement authentication logic here
            if (account.Username == "sqlUsername" && account.Password == "sqlPassword")
            {
                return true; // Authentication successful
            }
            else
            {
                return false; // Authentication failed
            }

            // For example, check against a database or a predefined list of users
        }

        public bool authorizeAccess()
        {
            // Implement authorization logic here

            // For example, check the user's role or permissions


            // Return true if the user is authorized to access certain features, false otherwise
            return true; // Placeholder implementation
        }

    }
}
