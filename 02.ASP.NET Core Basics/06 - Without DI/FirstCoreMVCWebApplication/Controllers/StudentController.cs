using Microsoft.AspNetCore.Mvc;
using FirstCoreMVCWebApplication.Models;
using System.Text.Json;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            IStudent studentRepo = new StudentRepo();
            var students = studentRepo.GetStudents();
            return View(students);
        }

        public string GetStudents()
        {
            IStudent studentRepo = new StudentRepo();
            var students = studentRepo.GetStudents();
            return JsonSerializer.Serialize(students);
        }
    }
}

