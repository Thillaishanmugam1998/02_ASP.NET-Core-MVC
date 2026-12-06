using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class HomeController : Controller
    {
        // 1. View() with NO parameters (Default View Discovery):
        //    Looks for Index.cshtml in:
        //      (a) /Views/Home/Index.cshtml
        //      (b) /Views/Shared/Index.cshtml
        //      (c) /Pages/Shared/Index.cshtml
        //    URL: / or /Home or /Home/Index
        public ViewResult Index()
        {
            return View();
            // Other ways shown in the lesson:
            // return View("Test");                      // Relative view name
            // return View("Views/Home/Test.cshtml");    // Absolute path (.cshtml required)
            // return View("~/Views/Home/Test.cshtml");  // Absolute path starting with ~/
        }

        // 2. View(string viewName) - Relative View Name:
        //    Returns a view whose name is different from the action method name ("TestView").
        //    Looks for Views/Home/Test.cshtml (or Views/Shared/Test.cshtml).
        //    URL: /Home/TestView
        public ViewResult TestView()
        {
            return View("Test");
        }

        // 3. View(string viewName) - Absolute View File Path:
        //    Specifies the exact path from the application root (~/ or /).
        //    The ".cshtml" file extension is MANDATORY for absolute paths.
        //    URL: /Home/TestAbsolute
        public ViewResult TestAbsolute()
        {
            return View("~/Views/Home/Test.cshtml");
        }

        // 4. Another conventional action + matching view (Views/Home/About.cshtml):
        //    URL: /Home/About
        public ViewResult About()
        {
            return View();
        }
    }
}

