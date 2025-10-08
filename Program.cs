
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace LegacyMvc_Stateless_App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration settings from Web.config
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
            {
                ["webpages:Version"] = "3.0.0.0",
                ["webpages:Enabled"] = "false",
                ["ClientValidationEnabled"] = "true"
            });

            // Add services to the container
            builder.Services.AddControllersWithViews(options =>
            {
                // Configure MVC options based on Web.config settings
                if (builder.Configuration["ClientValidationEnabled"] == "true")
                {
                    // Client validation is enabled
                }
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            // Add session services
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                // Register all areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Register default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            // Initialize filters, routes, and bundles
            FilterConfig.RegisterGlobalFilters(builder.Services);
            RouteConfig.RegisterRoutes(app);
            BundleConfig.RegisterBundles(app);

            app.Run();
        }
    }

    // Static classes for compatibility with the original code
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(IServiceCollection services)
        {
            // Add global filters to MVC
            services.Configure<MvcOptions>(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(WebApplication app)
        {
            // Routes are configured in the UseEndpoints section
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(WebApplication app)
        {
            // In ASP.NET Core, bundling is typically handled by tools like webpack,
            // or by the built-in bundling and minification
        }
    }
}