// =============================================================================
// VIEWS IN ASP.NET CORE MVC
// Source: https://dotnettutorials.net/lesson/views-asp-net-core-mvc/
//
// URLs to test after running this app:
//   * /                      -> Views/Home/Index.cshtml
//   * /Home/Index            -> Views/Home/Index.cshtml
//   * /Home/TestView         -> Views/Home/Test.cshtml (via View("Test"))
//   * /Home/TestAbsolute     -> Views/Home/Test.cshtml (via View("~/Views/Home/Test.cshtml"))
//   * /Home/About            -> Views/Home/About.cshtml
//   * /Student/GetStudentDetails/102 -> JSON output from StudentController
// =============================================================================

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Create a WebApplicationBuilder.
            var builder = WebApplication.CreateBuilder(args);

            // 2. Register MVC services (includes Razor View Engine support for .cshtml Views).
            //    (You can also use builder.Services.AddControllersWithViews(); for MVC without Razor Pages.)
            builder.Services.AddMvc();

            // 3. Build the WebApplication instance.
            var app = builder.Build();

            // 4. Enable Routing middleware.
            app.UseRouting();

            // 5. Map default conventional route "{controller=Home}/{action=Index}/{id?}".
            //    When "/" is requested, it calls HomeController.Index(), which returns Views/Home/Index.cshtml.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            // 6. Start listening for HTTP requests.
            app.Run();
        }
    }
}

