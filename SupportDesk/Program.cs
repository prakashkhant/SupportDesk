using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Models;
using Rotativa.AspNetCore;
using Microsoft.AspNetCore.Hosting;
namespace SupportDesk
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
               .AddCookie(options =>
               {
                   options.LoginPath = "/Account/Login";
                   options.AccessDeniedPath = "/Account/Login";
               });

            builder.Services.AddAuthorization();

            builder.Services.AddDbContext<SupportDeskDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            var app = builder.Build();
            var env = app.Environment;
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();              // ? FIRST

            app.UseAuthentication();       // ? AFTER routing
            app.UseAuthorization(); 
            app.UseSession();              // (ok here)
                                           // ? AFTER authentication
            RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");

            app.MapControllerRoute(
                name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}"   )   ;
            app.Run();

        }
    }
}
