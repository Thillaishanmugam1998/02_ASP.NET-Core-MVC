#region 1. AddControllers() - Web API Applications (Controllers only, No Views/Razor Pages)
// Note: Keep only ONE region active at a time (comment out this region before uncommenting Region 2, 3, or 4),
// because a C# project can only have one Main entry point.

namespace SampleWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Create the WebApplicationBuilder (sets up configuration, logging, Kestrel, and DI container).
            var builder = WebApplication.CreateBuilder(args);

            // 2. Register ONLY Web API / Controller services into the DI container (BEFORE builder.Build()).
            //    - Included features: Controllers, Model Binding, API Explorer (for Swagger),
            //      Authorization, CORS, Validation, Formatter Mapping (JSON/XML).
            //    - NOT included: Views, Razor Pages, Tag Helpers, TempData, Antiforgery, Memory Cache.
            //    - Suitable for: Lightweight RESTful Web APIs without HTML Views or Razor Pages.
            builder.Services.AddControllers();

            // 3. Build the WebApplication instance (locks service registration).
            var app = builder.Build();

            // 4. Enable endpoint routing middleware to match incoming URLs to endpoints.
            app.UseRouting();

            // 5. Map controller endpoints:
            //    - In real Web APIs, attribute routing with app.MapControllers() is normally used.
            //    - MapDefaultControllerRoute() also works with AddControllers() for conventional URLs
            //      like "/" -> HomeController.Index(), so running this sample immediately shows output.
            app.MapDefaultControllerRoute();
            // app.MapControllers(); // <-- Use this when controllers use [Route("api/[controller]")] attributes.

            // 6. Start listening for incoming HTTP requests.
            app.Run();
        }
    }
}
#endregion

#region 2. AddControllersWithViews() - Traditional MVC Web Applications (Controllers + Views)
// Uncomment this region (and comment out Region 1) to test AddControllersWithViews().

//namespace SampleWebApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            // 1. Create the WebApplicationBuilder.
//            var builder = WebApplication.CreateBuilder(args);
//
//            // 2. Register MVC Controller + Razor View services into the DI container (BEFORE builder.Build()).
//            //    - Included features: Everything in AddControllers() PLUS Views (.cshtml),
//            //      Tag Helpers, TempData, Antiforgery (CSRF protection), and Memory Cache.
//            //    - NOT included: Razor Pages.
//            //    - Suitable for: Standard ASP.NET Core MVC web applications that use Controllers & Views.
//            builder.Services.AddControllersWithViews();
//
//            // 3. Build the WebApplication instance.
//            var app = builder.Build();
//
//            // 4. Enable endpoint routing middleware.
//            app.UseRouting();
//
//            // 5. Map conventional MVC route "{controller=Home}/{action=Index}/{id?}".
//            app.MapDefaultControllerRoute();
//
//            // 6. Run the web application.
//            app.Run();
//        }
//    }
//}
#endregion

#region 3. AddRazorPages() - Razor Pages Applications (Page-Centric, No Controllers)
// Uncomment this region (and comment out Region 1) to test AddRazorPages().

//namespace SampleWebApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            // 1. Create the WebApplicationBuilder.
//            var builder = WebApplication.CreateBuilder(args);
//
//            // 2. Register ONLY Razor Pages services into the DI container (BEFORE builder.Build()).
//            //    - Included features: Razor Pages, Model Binding, Authorization, Validation,
//            //      Antiforgery, TempData, Tag Helpers, and Memory Cache.
//            //    - NOT included: MVC Controllers, MVC Views, API Explorer, CORS, Formatter Mapping.
//            //    - Suitable for: Page-focused web apps using a Pages/ folder (e.g., Pages/Index.cshtml)
//            //      without traditional MVC Controllers.
//            builder.Services.AddRazorPages();
//
//            // 3. Build the WebApplication instance.
//            var app = builder.Build();
//
//            // 4. Enable endpoint routing middleware.
//            app.UseRouting();
//
//            // 5. Map Razor Pages endpoints (looks for .cshtml files inside the Pages/ folder).
//            app.MapRazorPages();
//
//            // 6. Run the web application.
//            app.Run();
//        }
//    }
//}
#endregion

#region 4. AddMvc() - Mixed Applications (Controllers + Views + Razor Pages)
// Uncomment this region (and comment out Region 1) to test AddMvc().

//namespace SampleWebApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            // 1. Create the WebApplicationBuilder.
//            var builder = WebApplication.CreateBuilder(args);
//
//            // 2. Register ALL MVC and Razor Pages services into the DI container (BEFORE builder.Build()).
//            //    - Included features: ALL 13 features (Controllers, Views, Razor Pages, Model Binding,
//            //      API Explorer, Authorization, CORS, Validation, Formatter Mapping, Antiforgery,
//            //      TempData, Tag Helpers, Memory Cache).
//            //    - Note: Avoid using AddMvc() when you only need API or only MVC or only Razor Pages,
//            //      because loading unused services adds unnecessary overhead.
//            //    - Suitable for: Mixed applications that use BOTH MVC (Controllers + Views) AND Razor Pages.
//            builder.Services.AddMvc();
//
//            // 3. Build the WebApplication instance.
//            var app = builder.Build();
//
//            // 4. Enable endpoint routing middleware.
//            app.UseRouting();
//
//            // 5. Map MVC controller routes (and Razor Pages endpoints if you also add a Pages/ folder).
//            app.MapDefaultControllerRoute();
//            // app.MapRazorPages(); // <-- Also add this line if the app contains Razor Pages.
//
//            // 6. Run the web application.
//            app.Run();
//        }
//    }
//}
#endregion

