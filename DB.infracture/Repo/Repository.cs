using DB.Application.InterFace;
using DB.Domaine.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DB.infracture.Repo
{
    public class Repository<T> : IGenaricRepo<T> where T : class , IEntity
    {
        private readonly List<T> _rep = new();

        public Task<bool> Add(T entity)
        {
            _rep.Add(entity);
            return Task.FromResult(true);
        }

        public Task<bool> Delete(T entity)
        {
            bool removed = _rep.Remove(entity);
            return Task.FromResult(removed);
        }

        public Task<IEnumerable<T>> GetAll()
        {
            return Task.FromResult(_rep.AsEnumerable());
        }

        public Task<T?> GetById(int id)
        {
            var result = _rep.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(result);
        }

        public Task<bool> Update(T entity)
        {
            var existing = _rep.FirstOrDefault(x => x.Id == entity.Id);
            if (existing is null)
                return Task.FromResult(false);

            int index = _rep.IndexOf(existing);
            _rep[index] = entity;
            return Task.FromResult(true);
        }
    }

   
}
