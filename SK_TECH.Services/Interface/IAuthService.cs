using SK_TECH.DomainModels.Entites;
using SK_TECH.Shared_Utilies.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Services.Interface
{
    public interface IAuthService
    {
            bool CreateUser(User user, string Password);
            bool SignOut();
            UserModel AuthenticateUser(string Username, string Password);
            User GetUser(string Username);
            bool CreateAdminUser(User user, string Password);
            bool ValidateToken(string token);
    }
}
