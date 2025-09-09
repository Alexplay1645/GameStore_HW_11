using GameStore.Models;
using System.Collections.Generic;

namespace GameStore.Interfaces
{
    public interface IProduct
    {
        IEnumerable<Product> GetAll(int? categoryId = null);
        void Add(Product product);
        void Update(Product product);
        void UpdateAll(IEnumerable<Product> products);
        void Delete(int id);
    }
}
