using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Domain.Concrete;
using Domain.Entities;
using System.Data.Entity.Migrations.Model;

namespace Domain.Controllers
{
    public class HomeController : Controller
    {
        private ProductContext _context;

        public HomeController() {
            _context = new ProductContext();
            _context.Database.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            List<Product> products;
            using(var context = new ProductContext())
            {

                var categories = context.Categories.ToList();

                // === Delete Database ===
                //context.Database.Delete();

                // === Insert Category =====
                //var category = new Category();
                //category.Name = "Breverage";
                //context.Categories.Add(category);

                var category = context.Categories.FirstOrDefault(c => c.Name.ToLower() == "breverage");
                if(category == null)
                {
                    category = new Category();
                    category.Name = "Breverage";
                    context.Categories.Add(category);
                }


                // === Insert Product =====
                var product = new Product();
                product.Name = "Product A";
                product.Price = 100M;
                product.Description = "Product A is awesome";
                product.Category = category;
                product.Status = ProductStatus.Active;

                category.Products?.Add(product);

                context.Products.Add(product);
                context.SaveChanges();

                int latestId = product.ProductId;

                var listOfBreverage = context.Categories.Where(c => c.Id == category.Id).ToList()[0].Products;

                // === Update Product ===

                // var updatedProduct = context.products.Find(latestId);
                // var updatedProduct = context.products.FirstOrDefault(p => p.ProductId == latestId );
                //var updatedProduct = context.products.Where(p => p.ProductId > 0)
                //                                     .OrderBy(p => p.ProductId)
                //                                     .Skip(2).Take(3).ToList()[0];

                var updatedProduct = (from p in context.Products
                                     where p.ProductId > 0
                                     orderby p.ProductId
                                     select p).ToList()[0];

                if(updatedProduct != null)
                {
                    updatedProduct.Price = 200M;
                    updatedProduct.Name = "New Product";
                    updatedProduct.Category = category;
                    context.SaveChanges();
                }

                //var deletedProduct = context.Products.OrderByDescending(p => p.ProductId).ToList();
                //if (deletedProduct[0] != null)
                //{
                //    context.Products.Remove(deletedProduct[0]);
                //    context.SaveChanges();
                //}

                products = context.Products.ToList();
            }
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
