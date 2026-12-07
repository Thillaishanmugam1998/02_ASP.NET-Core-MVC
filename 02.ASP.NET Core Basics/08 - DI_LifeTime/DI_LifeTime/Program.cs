using DI_LifeTime.Models;

namespace DI_LifeTime
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC services to the container
            builder.Services.AddMvc();

            // Register Application Services with AddScoped and AddTransient lifetimes:
            // Scoped: One instance of StudentRepository per HTTP request
            //         (shared between HomeController and SomeOtherService in the same request).
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();

            // Transient: A new instance of SomeOtherService every time it is requested.
            builder.Services.AddTransient<SomeOtherService>();

            // Note: To test Singleton vs Scoped vs Transient on IStudentRepository,
            //       replace AddScoped above with:
            //   builder.Services.AddSingleton<IStudentRepository, StudentRepository>();
            //   builder.Services.AddTransient<IStudentRepository, StudentRepository>();

            var app = builder.Build();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}
