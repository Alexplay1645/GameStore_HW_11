using GameStore.Models;
using System.Collections.Generic;

namespace GameStore.Interfaces
{
    public interface ICategory
    {
        IEnumerable<Category> GetAll();
        void Update(Category category);
        void UpdateAll(IEnumerable<Category> categories);
    }
}
