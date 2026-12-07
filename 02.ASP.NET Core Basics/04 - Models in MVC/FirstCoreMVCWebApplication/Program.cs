// =============================================================================
// MODELS IN ASP.NET CORE MVC
// Source: https://dotnettutorials.net/lesson/model-asp-net-core-mvc/
//
// URLs to test after running this app:
//   * /Student/GetStudentDetails/101 -> Returns JSON for James
//   * /Student/GetStudentDetails/102 -> Returns JSON for Smith
//   * /Student/GetStudentDetails/104 -> Returns JSON for Sara
// (Note: Visiting "/" returns 404 because no HomeController is added in this demo.)
// =============================================================================

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Create a WebApplicationBuilder with default configuration, logging, and DI container.
            var builder = WebApplication.CreateBuilder(args);

            // 2. Add MVC services to the DI service container (Controllers, Views, Model Binding, JSON, etc.).
            builder.Services.AddMvc();

            // 3. Build the WebApplication instance.
            var app = builder.Build();

            // 4. Enable Routing middleware to match incoming HTTP requests to controller endpoints.
            app.UseRouting();

            // 5. Map conventional MVC route "{controller=Home}/{action=Index}/{id?}".
            //    When you request /Student/GetStudentDetails/102:
            //      * controller = Student -> StudentController
            //      * action     = GetStudentDetails
            //      * id         = 102 -> passed to GetStudentDetails(int Id)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            // 6. Start the web server and listen for incoming HTTP requests.
            app.Run();
        }
    }
}

