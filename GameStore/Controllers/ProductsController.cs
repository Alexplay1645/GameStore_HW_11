using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GameStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProduct _productRepo;
        private readonly ICategory _categoryRepo;
        private const int PageSize = 5;

        public ProductsController(IProduct productRepo, ICategory categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public IActionResult Index(int? categoryId, string searchQuery, int page = 1)
        {
            var products = _productRepo.GetAll(categoryId).AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                products = products.Where(p => p.Name.Contains(searchQuery));
            }

            int totalItems = products.Count();
            var items = products
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var vm = new ProductsIndexViewModel
            {
                Products = items,
                Categories = _categoryRepo.GetAll().ToList(),
                SelectedCategoryId = categoryId,
                SearchQuery = searchQuery,
                CurrentPage = page,
                TotalPages = (int)System.Math.Ceiling(totalItems / (double)PageSize),
                NewProduct = new Product()
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult UpdateAllProducts(ProductsIndexViewModel vm)
        {
            _productRepo.UpdateAll(vm.Products);
            return RedirectToAction("Index", new { categoryId = vm.SelectedCategoryId, searchQuery = vm.SearchQuery, page = vm.CurrentPage });
        }

        [HttpPost]
        public IActionResult AddProductInline(ProductsIndexViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _productRepo.Add(vm.NewProduct);
            }
            return RedirectToAction("Index", new { categoryId = vm.SelectedCategoryId, searchQuery = vm.SearchQuery, page = vm.CurrentPage });
        }
    }
}
