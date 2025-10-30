using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Application.InterFace
{
    public interface IGenaricRepo<T>
    {
        public Task<IEnumerable<T>> GetAll();
        public Task<T> GetById(int id);

        public Task<bool> Add(T entity);
        public Task<bool> Update(T entity);
        public Task<bool> Delete(T entity);

    }
}
