// =============================================================================
// TEMPDATA IN ASP.NET CORE MVC
// Source: https://dotnettutorials.net/lesson/tempdata-in-asp-net-core-mvc/
//
// URLs to test after running this app:
//   * /                -> ProductController.Index() (default route)
//   * /Product         -> ProductController.Index()
//   * /Product/Create  -> ProductController.Create() (GET & POST with TempData)
// =============================================================================

namespace TempDataDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container (CookieTempDataProvider is enabled by default).
            builder.Services.AddControllersWithViews();

            // Optional: To switch from Cookie-based TempData to Session-based TempData:
            // builder.Services.AddSession(options =>
            // {
            //     options.IdleTimeout = TimeSpan.FromMinutes(20);
            //     options.Cookie.HttpOnly = true;
            //     options.Cookie.IsEssential = true;
            // });
            // builder.Services.AddSingleton<ITempDataProvider, SessionStateTempDataProvider>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Optional (required only when using SessionStateTempDataProvider):
            // app.UseSession();

            app.UseRouting();

            app.UseAuthorization();

            // Configuring Product Controller Index Action Method as Home Page
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Product}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}

