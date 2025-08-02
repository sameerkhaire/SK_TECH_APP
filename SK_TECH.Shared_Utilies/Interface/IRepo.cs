using SK_TECH.Shared_Utilies.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Interface
{
    public interface IRepo<T> where T : class
    {
        IEnumerable<T> GetAll();
        T Find(object Id);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
        void Delete(object Id);
        int SaveChanges();
    }
}
