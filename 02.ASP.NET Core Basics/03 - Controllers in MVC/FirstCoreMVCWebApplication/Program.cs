// =============================================================================
// CONTROLLERS IN ASP.NET CORE MVC (Empty Template Setup)
// Source: https://dotnettutorials.net/lesson/controllers-asp-net-core-mvc/
//
// URLs to test after running this app:
//   1) /student/GetAllStudents              -> "Return All Students"
//   2) /student/GetStudentsByName?name=james -> "Return All Students with Name : james"
// (Note: Visiting "/" will return 404 because no HomeController is added in this demo;
//  the default route below looks for HomeController.Index() when URL is "/".)
// =============================================================================

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Create a WebApplicationBuilder, which provides configuration settings,
            //    logging, Kestrel server, and the Dependency Injection (DI) container.
            var builder = WebApplication.CreateBuilder(args);

            // 2. Add MVC services to the DI service container (BEFORE builder.Build()).
            //    An Empty project template does NOT include MVC services by default.
            //    AddMvc() registers support for Controllers, Views, Razor Pages, Model Binding, etc.
            //    (For MVC-only apps without Razor Pages, AddControllersWithViews() is also used.)
            builder.Services.AddMvc();

            // 3. Build the WebApplication instance (locks DI registrations and prepares pipeline).
            var app = builder.Build();

            // 4. Enable Routing middleware in the HTTP request processing pipeline.
            //    UseRouting() inspects incoming URLs and matches them to controller endpoints.
            app.UseRouting();

            // 5. Map the conventional controller route: "{controller=Home}/{action=Index}/{id?}"
            //    - Matches URLs like /Student/GetAllStudents -> StudentController.GetAllStudents()
            //    - If no controller/action is specified ("/"), it defaults to HomeController.Index().
            //    - At runtime, MVC uses Reflection via IControllerActivator (DefaultControllerActivator)
            //      to Create() the Controller instance, invoke the action method, and Release() it.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=GetAllStudents}/{id?}"
            );

            // 6. Run the application and start listening for incoming HTTP requests.
            app.Run();
        }
    }
}

