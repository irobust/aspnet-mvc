using DemoWebApp.Controllers;
using DemoWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApp.ViewComponents
{
    public class NavBarViewComponent : ViewComponent
    {
        private MenuItemRepository _repository;

        public NavBarViewComponent()
        {
            _repository = new MenuItemRepository();
        }

        public IViewComponentResult Invoke(Product product)
        {

            return View(_repository.getProducts());
        }
    }
}
