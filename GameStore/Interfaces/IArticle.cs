using GameStore.Models;
using System.Collections.Generic;

namespace GameStore.Interfaces
{
    public interface IArticle
    {
        IEnumerable<Article> GetLatest(int count);
        void Add(Article article);
        IEnumerable<Article> GetAll();
    }
}
