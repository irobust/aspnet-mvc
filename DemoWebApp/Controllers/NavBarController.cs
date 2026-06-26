using DemoWebApp.Abstract;
using DemoWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApp.Controllers
{
    public class NavBarController : Controller
    {
        private IMenuItemRepository repo;

        public NavBarController()
        {
            repo = new MenuItemRepository();
        }

        [Route("Navbar/Menu")]
        public PartialViewResult Menu()
        {
            return PartialView(repo.getProducts());
        }
    }
}
