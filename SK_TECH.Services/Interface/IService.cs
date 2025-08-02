using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Services.Interface
{
    public interface IService<T> where T : class
    {
        IEnumerable<T> GetAll();
        T Find(object Id);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
        void Delete(object Id);
    }
}
