using GameStore.Interfaces;
using GameStore.Models;
using System.Collections.Generic;
using System.Linq;

namespace GameStore.Repositories
{
    public class CategoryRepository : ICategory
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> GetAll()
        {
            return _context.Categories.ToList();
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void UpdateAll(IEnumerable<Category> categories)
        {
            _context.Categories.UpdateRange(categories);
            _context.SaveChanges();
        }
    }
}
