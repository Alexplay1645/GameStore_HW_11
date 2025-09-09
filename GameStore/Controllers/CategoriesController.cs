using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GameStore.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategory _categoryRepo;

        public CategoriesController(ICategory categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepo.GetAll().ToList();
            return View(categories);
        }

        [HttpPost]
        public IActionResult UpdateAllCategories(List<Category> categories)
        {
            _categoryRepo.UpdateAll(categories);
            return RedirectToAction("Index");
        }
    }
}
