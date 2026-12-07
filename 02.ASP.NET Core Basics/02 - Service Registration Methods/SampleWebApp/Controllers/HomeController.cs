using Microsoft.AspNetCore.Mvc;

namespace SampleWebApp.Controllers
{
    // HomeController inherits from Microsoft.AspNetCore.Mvc.Controller,
    // which provides MVC controller features such as returning views, content, JSON, etc.
    public class HomeController : Controller
    {
        // Default action method for HomeController.
        // Accessible via "/" or "/Home" or "/Home/Index" when controller routing is configured.
        public IActionResult Index()
        {
            return Content("this is Index action from MVC controller");
        }
    }
}

