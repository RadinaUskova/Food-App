using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer
{
    public class User : IdentityUser
    {
        public User()
        {

        }

        public User(string name)
        {
            Id = Guid.NewGuid().ToString();
        }

        public User(string username, string email, string phone)
        {
            Id = Guid.NewGuid().ToString();
            UserName = username;
            Email = email;
            PhoneNumber = phone;
        }
    }
}
