using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BanaagClinicManagement.Main_Classes.For_Account;

namespace BanaagClinicManagement.Main_Classes
{
    internal class Account 
    {
        private int nurseId;
        private string userName;
        private string userPassword;
        private string userFirstName;
        private string userLastName;
        private string userAddress;
        private string userContactNumber;
        private DateTime logAt;
        private DateTime createdAt;
        private DateTime updatedAt;
        private DateTime deletedAt;


        public Account(string username, string password)
        {
            this.userName = username;
            this.userPassword = password;
        }

        public string Username
        {
            get { return userName; }
            set { userName = value; }
        }

        public string Password
        {
            get { return userPassword; }
            set { userPassword = value; }
        }

        AuthenticationService authenticationService = new AuthenticationService();

        public bool Authenticate()
        {
            return authenticationService.authenticate(Username, Password);
        }
    }
}
