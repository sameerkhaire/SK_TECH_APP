using SK_TECH.DAL;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Implementation
{
    public class Repo<T> : IRepo<T> where T : class
    {
        protected AppDbContext _db;
        public Repo(AppDbContext db) { _db = db; }
        public void Add(T entity)
        {
            _db.Set<T>().Add(entity);
        }

        public void Delete(object Id)
        {
            T entity = _db.Set<T>().Find(Id);
            if (entity != null)
            {
                _db.Set<T>().Remove(entity);
            }
        }

        public T Find(object Id)
        {
            return _db.Set<T>().Find(Id);
        }

        public IEnumerable<T> GetAll()
        {
            return _db.Set<T>().ToList();
        }

        public void Remove(T entity)
        {
            _db.Set<T>().Remove(entity);
        }

        public int SaveChanges()
        {
            return _db.SaveChanges();
        }

        public void Update(T entity)
        {
            _db.Set<T>().Update(entity);
        }
    }
}
