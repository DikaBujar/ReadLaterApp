using Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services;
using Services.Interfaces;

namespace ReadLater5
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
            services.AddDbContext<ReadLaterDataContext>(options =>
               options.UseSqlServer(
                   Configuration.GetConnectionString("DefaultConnection")));
            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ReadLaterDataContext>();

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IBookmarkService, BookmarkService>();
            services.AddScoped<IClickService, ClickService>();
            services.Configure<MailKitEmailSenderOptions>(Configuration.GetSection("EmailSenderOptions"));

            services.AddAuthentication(
               ).AddGoogle(options =>
               {
                   options.ClientId = Configuration["Google:Authentication:Google:ClientId"];
                   options.ClientSecret = Configuration["Google:Authentication:Google:ClientSecret"];
               });

            services.AddTransient<IEmailSender, EmailSender>();
            services.Configure<MailKitEmailSenderOptions>(options =>
            {
                options.Host_Address = "in-v3.mailjet.com";
                options.Host_Port = 587;
                options.Host_Username = "f241fcdeb221be703d53a325d4af0874";
                options.Host_Password = "1f66edbe71fa87ffb684aefc8efd52f2";
                options.Sender_EMail = "bujardika@gmail.com";
                options.Sender_Name = "Read Later";
                options.Host_SecureSocketOptions = MailKit.Security.SecureSocketOptions.StartTls;
            });

            //services.Configure<MailKitEmailSenderOptions>(options =>
            //{
            //    options.Host_Address = "smtp.mandrillapp.com";
            //    options.Host_Port = 587;
            //    options.Host_Username = "bujardika@gmail.com";
            //    options.Host_Password = "8dfcfa8c00c01685767bcb7b7a5a3f86-us17";
            //    options.Sender_EMail = "bujardika@gmail.com";
            //    options.Sender_Name = "BujarDika";
            //    options.Host_SecureSocketOptions = MailKit.Security.SecureSocketOptions.StartTls;
            //});

            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo
            //    {
            //        Title = "Read Later API",
            //        Version = "v1"
            //    });
            //    c.CustomSchemaIds(type => type.ToString());
            //});

            services.AddControllersWithViews();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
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

            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Read Later API");
            //});

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}
