using AspNetCoreGeneratedDocument;
using DemoWebApp.Abstract;
using DemoWebApp.Extensions;
using DemoWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApp.Controllers
{
    public class ProductController : Controller
    {
        private IProductRepository _product; 
        public ProductController(IProductRepository product = null) {
            if (product != null)
            {
                _product = product;
            }
        }


        public IActionResult Index()
        {
            ShoppingCart cart = new ShoppingCart();
            cart.products = new List<Product>
            {
                 new Product{ name="Product A", price=100.5M },
                 new Product{ name="Product B" },
                 new Product{ name="Product C", price=27.45M }
            };

            ViewBag.total = cart.TotalPrice();
            ViewData["total"] = cart.TotalPrice();
            ViewData["title"] = "List of Products";
            return View("Index", cart);
        }

        [HttpGet]
        [Route("Product/{id:regex(\\d+)}")]
        public IActionResult ById(int id)
        {
            MenuItemRepository items = new MenuItemRepository();
            var products = items.getProducts();
            var index = id - 1;
            Product product = products.ElementAt<Product>(index);

            return View("Detail", product);
        }

        [HttpGet]
        [Route("Product/{status:regex(created|available|unavailable)}")]
        public IActionResult ByName(string status)
        {
            IProductRepository product = new Product() { name = "Product E", price = 99.990M };
            ViewBag.total = 99.99M;
            return View("Detail", product);
        }
    }


}
