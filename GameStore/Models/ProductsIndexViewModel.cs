using System.Collections.Generic;

namespace GameStore.Models
{
    public class HomeIndexViewModel
    {
        public List<Article> LatestArticles { get; set; }
        public List<Product> LatestProducts { get; set; }
    }
}
