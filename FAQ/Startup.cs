/*Virginia Villalobos
 * COP4813.0M1
 * FAQ Filtering App
 * 
 * *Startup.cs
 * *added DB connection settings & routing
 * */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
//Imports for DbContext dependency injection
using Microsoft.EntityFrameworkCore;
using FAQ.Models;

namespace FAQ
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
            //Enable dependency injection for DbContext objects
            services.AddDbContext<FAQContext>(options => options.UseSqlServer(Configuration.GetConnectionString("FAQContext")));
            services.AddControllersWithViews(); //For routing
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                //add end points for routing/URL
                endpoints.MapControllerRoute(
                    name: "faqFilter",
                    pattern: "faq/{categoryId?}/{topicId?}",
                    defaults: new { controller = "FAQ", action = "Index" });
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            //
            
        }
    }
}
