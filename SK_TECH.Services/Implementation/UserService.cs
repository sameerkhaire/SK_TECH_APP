using SK_TECH.DomainModels.Entites;
using SK_TECH.Services.Interface;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Services.Implementation
{
    public class UserService : Service<User>, IUserService
    {
        public UserService(IRepo<User> repo) : base(repo)
        {
        }
    }
}
