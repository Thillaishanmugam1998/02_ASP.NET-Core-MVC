//#region 1. Minimal API - Basic WebApplication with Main Function
//// Note: Comment out this region before uncommenting Region 2 or Region 3,
//// because a C# project can only have one active Main entry point at a time.

//namespace SampleWebApp
//{
//    public class Program
//    {
//        // Main is the explicit entry point of the ASP.NET Core application.
//        // The 'args' parameter holds any command-line arguments passed at startup.
//        public static void Main(string[] args)
//        {
//            // 1. Create a WebApplicationBuilder pre-configured with defaults
//            //    (Kestrel web server, appsettings.json configuration, logging, and DI container).
//            var builder = WebApplication.CreateBuilder(args);

//            // 2. Build the WebApplication instance from the configured builder.
//            //    After Build(), you configure the HTTP request pipeline (middleware & endpoints).
//            var app = builder.Build();

//            // 3. Map an HTTP GET endpoint for the root URL ("/").
//            //    When a browser or client requests "/", it returns "Hello World!".
//            app.MapGet("/", () => "Hello World!");

//            // 4. Start the web server and begin listening for incoming HTTP requests.
//            //    This blocks until the application is shut down.
//            app.Run();
//        }
//    }
//}
//#endregion

//#region 2. MVC - Using AddMvc, UseRouting, and MapDefaultControllerRoute
//// Uncomment this region (and comment out Region 1) to test MVC with MapDefaultControllerRoute.

//namespace SampleWebApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            // 1. Initialize the WebApplicationBuilder with default configuration, logging, and DI.
//            var builder = WebApplication.CreateBuilder(args);

//            // 2. Register MVC services (Controllers, Views, Model Binding, Validation, etc.)
//            //    into the Dependency Injection (DI) container so the app can discover and run controllers.
//            builder.Services.AddMvc();

//            // 3. Build the WebApplication instance (locks service registration and prepares the pipeline).
//            var app = builder.Build();

//            // 4. Enable endpoint routing middleware.
//            //    UseRouting() inspects the incoming request URL and matches it to a registered route.
//            app.UseRouting();

//            // 5. Map the built-in default conventional MVC route:
//            //    "{controller=Home}/{action=Index}/{id?}"
//            //    If the URL is "/", it automatically routes to HomeController.Index().
//            app.MapDefaultControllerRoute();

//            // 6. Run the web application and start listening for HTTP requests.
//            app.Run();
//        }
//    }
//}
//#endregion

#region 3. MVC - Using AddMvc, UseRouting, and Custom MapControllerRoute
// Uncomment this region (and comment out Region 1 & Region 2) to test MVC with explicit MapControllerRoute.

namespace SampleWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Initialize the WebApplicationBuilder with default configuration, logging, and DI.
            var builder = WebApplication.CreateBuilder(args);

            // 2. Register MVC services in the DI container.
            builder.Services.AddMvc();

            // 3. Build the WebApplication instance.
            var app = builder.Build();

            // 4. Enable endpoint routing middleware to match incoming URLs to controller endpoints.
            app.UseRouting();

            // 5. Define an explicit conventional controller route instead of MapDefaultControllerRoute():
            //    - name: A unique name ("default") identifying this route configuration.
            //    - pattern: "{controller=Home}/{action=Index}/{id?}"
            //        * {controller=Home} -> Uses the first URL segment as controller name; defaults to HomeController.
            //        * {action=Index}    -> Uses the second URL segment as action name; defaults to Index().
            //        * {id?}             -> Optional third URL segment passed as an 'id' parameter.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            // 6. Run the web application and start listening for HTTP requests.
            app.Run();
        }
    }
}
#endregion
