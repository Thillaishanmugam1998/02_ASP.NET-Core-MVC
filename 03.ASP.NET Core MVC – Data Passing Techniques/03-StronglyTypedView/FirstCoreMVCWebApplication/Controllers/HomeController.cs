using FirstCoreMVCWebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Details()
        {
            // Using ViewBag
            ViewBag.Title = "Student Details Page";

            // Using ViewData
            ViewData["Header"] = "Student Details";

            // Creating Student Object to Hold Student data
            Student student = new Student()
            {
                StudentId = 101,
                Name = "James",
                Branch = "CSE",
                Section = "A",
                Gender = "Male"
            };

            // Pass the student model instance directly to the View
            return View(student);
        }
    }
}

