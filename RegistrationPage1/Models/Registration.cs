using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RegistrationPage1.Models
{

        public class RegistrationData
        {
            public string name { get; set; }
            public string email { get; set; }

            public string CreatePassword { get; set; }
            public string ConfirmPassword { get; set; }
        }
    public class LoginData
    {
        public string email { get; set; }

        public string Password { get; set; }
        
    }
}
