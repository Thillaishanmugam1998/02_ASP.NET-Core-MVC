using FirstCoreMVCWebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class StudentController : Controller
    {
        // Action Method: GetStudentDetails(int Id)
        // - Test URL: https://localhost:7006/Student/GetStudentDetails/102
        // - The "{id?}" segment in Program.cs binds "102" automatically to the 'Id' parameter.
        // - Returns the matching Student object serialized as JSON using Json().
        // - Note: Creating 'new StudentRepository()' directly makes StudentController tightly
        //   coupled to StudentRepository. Dependency Injection (DI) solves this in later lessons.
        public JsonResult GetStudentDetails(int Id)
        {
            StudentRepository repository = new StudentRepository();
            Student studentDetails = repository.GetStudentById(Id);
            return Json(studentDetails);
        }
    }
}

