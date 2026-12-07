using Microsoft.AspNetCore.Mvc;
using FirstCoreMVCWebApplication.Models;
using System.Text.Json;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudent _studentRepo;

        // 1. Constructor Injection (Standard / Recommended):
        // ASP.NET Core DI container automatically injects the registered IStudent implementation.
        public StudentController(IStudent studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public IActionResult Index()
        {
            var students = _studentRepo.GetStudents();
            return View(students);
        }

        public string GetStudents()
        {
            var students = _studentRepo.GetStudents();
            return JsonSerializer.Serialize(students);
        }

        // 2. Method Injection using [FromServices]:
        // Resolves IStudent directly for this action method without using the constructor field.
        public string GetStudentsFromServices([FromServices] IStudent studentRepo)
        {
            var students = studentRepo.GetStudents();
            return JsonSerializer.Serialize(students);
        }
    }
}
