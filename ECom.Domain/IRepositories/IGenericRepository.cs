using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECom.Domain.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> Add(T entity);
        Task<T> GetById(int id);
        Task<IEnumerable<T>> GetAll();

        Task Update(T entity);
        Task Delete(T entity);

    }
}
