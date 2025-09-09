using GameStore.Interfaces;
using GameStore.Models;
using System.Collections.Generic;
using System.Linq;

namespace GameStore.Repositories
{
    public class ArticleRepository : IArticle
    {
        private readonly ApplicationDbContext _context;

        public ArticleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Article> GetLatest(int count)
        {
            return _context.Articles
                .OrderByDescending(a => a.PublishedAt)
                .Take(count)
                .ToList();
        }

        public IEnumerable<Article> GetAll()
        {
            return _context.Articles
                .OrderByDescending(a => a.PublishedAt)
                .ToList();
        }

        public void Add(Article article)
        {
            _context.Articles.Add(article);
            _context.SaveChanges();
        }
    }
}
