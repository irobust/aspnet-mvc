using DemoWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApp.Controllers
{
    public class GreetingController : Controller
    {
        public IActionResult Index()
        {
            int hour = DateTime.Now.Hour;
            ViewBag.Greeting = hour < 12 ? "Good morning" : "Good afternooon";
            return View();
        }

        [HttpGet]
        public IActionResult Result()
        {
            //GuestResponse response = new GuestResponse();
            //response.name = "Phanupong";
            //response.email = "phanupong@ert.co.th";
            //response.phone = "0867728899";
            //response.willAttend = false;

            GuestResponse response = new GuestResponse()
            {
                name = "Phanupong",
                email = "phanupong@ert.co.th",
                phone = "0867728899",
                willAttend = true
            };

            if(isAllowDomain(response.email))
            {
                return View("Thanks", response);
            }
            return View();
        }

        private bool isAllowDomain(string email)
        {
            var allowedDomains = new[] { ".co.th", ".com" };
            return allowedDomains.Any(domain => email.Contains(domain));
        }

        [HttpGet]
        public IActionResult ReservationForm()
        {
            GuestResponse response = new GuestResponse();
            return View("ReservationForm", response);
        }

        [HttpPost]
        public IActionResult Reservation(GuestResponse guestResponse)
        {
            if (ModelState.IsValid)
            {
                return View("Thanks", guestResponse);
            }
            return View("ReservationForm", guestResponse);
        }
    }
}
