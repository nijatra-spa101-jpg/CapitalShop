using CapitalShop.Data;
using Microsoft.EntityFrameworkCore;

namespace CapitalShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<CapitalDbContext>(options =>
            {
                options.UseSqlServer("Server=DESKTOP-9MQMRD2\\SQLEXPRESS;Database=Capital;Trusted_Connection=True;TrustServerCertificate=True");
            });
            var app = builder.Build();

            app.MapGet("/", () => "Hello World!");
            app.UseStaticFiles();
            app.MapControllerRoute(
                name:"default",
                pattern:"{controller=Home}/{action=Index}"
                );

            app.Run();
        }
    }
}
