using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GameStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly IArticle _articleRepo;
        private readonly IProduct _productRepo;

        public HomeController(IArticle articleRepo, IProduct productRepo)
        {
            _articleRepo = articleRepo;
            _productRepo = productRepo;
        }

        public IActionResult Index()
        {
            var vm = new HomeIndexViewModel
            {
                LatestArticles = _articleRepo.GetLatest(3).ToList(),
                LatestProducts = _productRepo.GetAll().OrderByDescending(p => p.Id).Take(5).ToList()
            };

            return View(vm);
        }
    }
}
