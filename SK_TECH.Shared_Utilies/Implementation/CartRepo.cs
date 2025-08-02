using Microsoft.EntityFrameworkCore;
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
    internal class CartRepo:Repo<Cart>,ICartRepo
    {
        public CartRepo(AppDbContext db) : base(db)
        {
        }

        private AppDbContext dbContext
        {
            get
            {
                return _db as AppDbContext;
            }
        }



        public bool SaveCart(Cart cart)
        {
            dbContext.Carts.Add(cart);
            dbContext.SaveChanges();
            return true;
        }

        public bool CheckCartExist(Guid id)
        {
            return dbContext.Carts.Where(c => c.Id == id).Any();
        }
    }
}
