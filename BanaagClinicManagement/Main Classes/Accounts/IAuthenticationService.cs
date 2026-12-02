using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.Main_Classes
{
    interface IAuthenticationService
    {
        bool authenticate(string username, string password);
        bool authorizeAccess();
    }
}
