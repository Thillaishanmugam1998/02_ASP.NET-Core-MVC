// =============================================================================
// POST-REDIRECT-GET (PRG) PATTERN IN ASP.NET CORE MVC
// Source: https://dotnettutorials.net/lesson/post-redirect-get-prg-pattern-example-in-asp-net-core/
//
// URLs to test after running this app:
//   * /                      -> FeedbackController.Create() (default route)
//   * /Feedback/Create       -> FeedbackController.Create() (GET)
//   * /Feedback/CreatePOST   -> FeedbackController.CreatePOST() (POST -> 302 Redirect)
//   * /Feedback/Confirmation -> FeedbackController.Confirmation() (GET)
// =============================================================================

namespace PRGPatternExample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC services (Controllers + Views, includes CookieTempDataProvider)
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            // Default route opens the Submit Feedback form
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Feedback}/{action=Create}/{id?}"
            );

            app.Run();
        }
    }
}

