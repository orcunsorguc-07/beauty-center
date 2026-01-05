using Microsoft.EntityFrameworkCore;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.UserContext;
using static OS.BeautyCenterWebUI.Models.UserContext.ICurrentUser;

namespace OS.BeautyCenterWebUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Host.UseContentRoot(Directory.GetCurrentDirectory())
              .ConfigureAppConfiguration((hostingContext, config) =>
              {
                  if (builder.Environment.IsDevelopment())
                  {
                      config.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
                  }
                  else
                  {
                      config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                  }
                  config.AddEnvironmentVariables();
                  if (args != null)
                  {
                      config.AddCommandLine(args);
                  }
              })
               .ConfigureServices((hostContext, services) =>
               {
                   IConfiguration configuration = hostContext.Configuration;
                   services.AddSingleton<IConfiguration>(configuration);    

                   ICurrentUser currentUser = new CurrentUser();
                   services.AddSingleton(currentUser);

                   if (builder.Environment.IsDevelopment())
                   {
                       services.AddDbContext<BeautyCenterDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("LocalDb")));
                   }
                   else
                   {
                       services.AddDbContext<BeautyCenterDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("LocalDb")));
                   }
               });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
#pragma warning disable ASP0014
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapAreaControllerRoute(
                    name: "Management",
                    areaName: "Management",
                    pattern: "Management/{controller=Dashboard}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller}/{action}/{id?}");

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                    .WithStaticAssets();
            });
#pragma warning restore ASP0014

            app.Run();
        }
    }
}
