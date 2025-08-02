using SK_TECH.DAL;
using SK_TECH.DomainModels.Entites;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Implementation
{
    public class UserRepo : Repo<User>, IUserRepo
    {
        public UserRepo(AppDbContext db) : base(db)
        {
        }
    }
}
