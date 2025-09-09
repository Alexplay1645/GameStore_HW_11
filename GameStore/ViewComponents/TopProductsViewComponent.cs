using Microsoft.AspNetCore.Mvc;
using GameStore.Models;

namespace GameStore.ViewComponents
{
    public class TopProductsViewComponent : ViewComponent
    {
        private readonly IProductRepository _productRepository;

        public TopProductsViewComponent(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IViewComponentResult Invoke()
        {
            var topProducts = _productRepository.GetTop10BySales();
            return View(topProducts);
        }
    }
}
