using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.BLL;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using SmartATS.DAL.Contexts;

namespace Smart_ATS.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            // ---- DAL: database ----
            builder.Services.AddDbContext<AppDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ---- Identity ----
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredLength = 6;
                    options.User.RequireUniqueEmail = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<AppDBContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            // ---- BLL: repositories, Core engine/parser and all services ----
            // CVs are stored outside wwwroot (FR-CV-04). Override with "Storage:CvRoot" in appsettings.json if needed.
            var cvRoot = builder.Configuration["Storage:CvRoot"];
            if (string.IsNullOrWhiteSpace(cvRoot))
                cvRoot = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "cvs");
            builder.Services.AddSmartAtsBll(cvRoot);

            var app = builder.Build();

            // ---- Apply migrations + seed roles, the default admin and the skills dictionary ----
            using (var scope = app.Services.CreateScope())
            {
                await DbInitializer.InitializeAsync(scope.ServiceProvider);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            await app.RunAsync();
        }
    }
}
