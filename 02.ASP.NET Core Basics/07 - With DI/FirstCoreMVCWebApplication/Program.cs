using FirstCoreMVCWebApplication.Models;

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register MVC Framework Services (Controllers + Views)
            builder.Services.AddControllersWithViews();

            // Register Application Service in the built-in DI Container:
            // Scoped: One instance per HTTP request (recommended for repositories / DbContext).
            // Other options:
            //   builder.Services.AddTransient<IStudent, StudentRepo>(); // New instance every time requested
            //   builder.Services.AddSingleton<IStudent, StudentRepo>(); // Single shared instance for app lifetime
            builder.Services.AddScoped<IStudent, StudentRepo>();

            var app = builder.Build();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}
