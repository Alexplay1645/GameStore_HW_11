using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticle _articleRepo;

        public ArticlesController(IArticle articleRepo)
        {
            _articleRepo = articleRepo;
        }

        public IActionResult Index()
        {
            var articles = _articleRepo.GetAll();
            return View(articles);
        }

        public IActionResult Create()
        {
            return View(new Article());
        }

        [HttpPost]
        public IActionResult Create(Article article)
        {
            if (ModelState.IsValid)
            {
                _articleRepo.Add(article);
                return RedirectToAction("Index");
            }
            return View(article);
        }
    }
}
