using SK_TECH.Services.Interface;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Services.Implementation
{
    public class Service<T> : IService<T> where T : class
    {
        private IRepo<T> _repo;
        public Service(IRepo<T> repo) { _repo = repo; }
        public void Add(T entity)
        {
           _repo.Add(entity);
            _repo.SaveChanges();
        }

        public void Delete(object Id)
        {
            _repo.Delete(Id);
            _repo.SaveChanges();
        }

        public T Find(object Id)
        {
           return _repo.Find(Id);
        }

        public IEnumerable<T> GetAll()
        {
            return _repo.GetAll();
        }

        public void Remove(T entity)
        {
            _repo.Remove(entity);
            _repo.SaveChanges();
        }

        public void Update(T entity)
        {
            _repo.Update(entity);
            _repo.SaveChanges();
        }
    }
}
