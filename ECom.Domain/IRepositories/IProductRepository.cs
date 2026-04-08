using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECom.Domain.Entities;

namespace Domain.IRepositories
{
    public interface IProductRepository
    {
        void Add(Product product);
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Update(Product product);
        void Delete(int id);
    }
}
