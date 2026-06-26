using DemoWebApp.Abstract;
using DemoWebApp.Controllers;
using DemoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;

namespace DemoAppTest
{
    [TestClass]
    public class ProductControllerTest
    {
        private readonly ProductController _controller;
        public ProductControllerTest()
        {
            _controller = new ProductController();
        }

        [TestMethod]
        public void ShouldLoadIndexView()
        {
            // Arrange

            // Action
            var result = _controller.Index() as ViewResult;

            // Assert
            Assert.IsTrue(result == null || result?.ViewName == "Index");
        }

        [TestMethod]
        public void ShouldLoadProductById()
        {
            var result = (ViewResult) _controller.ById(3);
            Product model = (Product) result.Model ?? new Product { name="Test" };
            Assert.IsInstanceOfType(result?.Model, typeof(Product));
            Assert.AreEqual(model.name, "Product D");
        }

        [TestMethod]
        public void ShouldHaveViewData()
        {
            var result = (ViewResult)_controller.ByName("available");
            var controllerTotal = (decimal?) _controller.ViewBag.total;
            var viewTotal = (decimal?) result?.ViewData["total"];

            Assert.IsInstanceOfType(controllerTotal, typeof(decimal));
            Assert.AreEqual(controllerTotal, viewTotal);

        }

        [TestMethod]
        public void SholdFakeProduct()
        {
            var fakeProduct = new Product() { name = "Fake Product", price = 100M };

            var controller = new ProductController(fakeProduct);
            var result = (ViewResult) controller.ById(3);

            Assert.IsTrue(result.ViewName != null);
        }
    }
}