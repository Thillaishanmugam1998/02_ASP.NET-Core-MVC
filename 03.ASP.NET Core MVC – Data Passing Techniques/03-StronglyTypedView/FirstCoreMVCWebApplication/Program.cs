// =============================================================================
// STRONGLY TYPED VIEW IN ASP.NET CORE MVC
// Source: https://dotnettutorials.net/lesson/strongly-typed-view-asp-net-core-mvc/
//
// URLs to test after running this app:
//   * /              -> Views/Home/Details.cshtml (default route)
//   * /Home/Details  -> Views/Home/Details.cshtml
// =============================================================================

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC services (Controllers + Views) to the DI container
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseRouting();

            // Map default route to HomeController.Details() so both "/" and "/Home/Details" work
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Details}/{id?}"
            );

            app.Run();
        }
    }
}

