using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    // =========================================================================
    // WHAT IS A CONTROLLER?
    // 1. A Controller is a special C# class (in the Controllers folder) that
    //    handles incoming HTTP requests, interacts with Models, and returns a response.
    // 2. Rules for Controllers:
    //    - Naming Convention: Must end with the "Controller" suffix (e.g., StudentController).
    //    - Inheritance: Inherits from Controller (for MVC with Views/TempData/ViewBag/ViewData)
    //      which itself inherits from ControllerBase (for Request/Response/HttpContext/ModelState).
    // =========================================================================
    public class StudentController : Controller
    {
        // ---------------------------------------------------------------------
        // ACTION METHOD 1: GetAllStudents()
        // - Every public method in a Controller is called an Action Method.
        // - URL Pattern: http://localhost:<port>/Student/GetAllStudents
        // - Note: Here we return a plain string for learning purposes; in real apps,
        //   action methods typically return IActionResult (View, Json, Redirect, etc.).
        // ---------------------------------------------------------------------
        public string GetAllStudents()
        {
            return "Return All Students";
        }

        // ---------------------------------------------------------------------
        // ACTION METHOD 2: GetStudentsByName(string name)
        // - Demonstrates passing parameters to an Action Method via Query String.
        // - URL Pattern: http://localhost:<port>/Student/GetStudentsByName?name=james
        // - ASP.NET Core Model Binding automatically maps "?name=james" from the
        //   query string into the 'name' parameter of this method.
        // ---------------------------------------------------------------------
        public string GetStudentsByName(string name)
        {
            return $"Return All Students with Name : {name}";
        }
    }
}

