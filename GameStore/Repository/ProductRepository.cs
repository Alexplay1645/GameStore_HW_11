using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace GameStore.Repositories
{
    public class ProductRepository : IProduct
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll(int? categoryId = null)
        {
            if (categoryId.HasValue)
                return _context.Products.Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId.Value).ToList();

            return _context.Products.Include(p => p.Category).ToList();
        }

        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void UpdateAll(IEnumerable<Product> products)
        {
            _context.Products.UpdateRange(products);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Product> GetTop10BySales()
        {
            return _context.Products
                .OrderByDescending(p => p.Orders.Count)
                .Take(10)
                .ToList();
        }
    }
}
