using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SEP490_G161_Fall2025_HRMS_FE.Middlewares;
using SEP490_G161_Fall2025_HRMS_FE.Sevices;
using System.Text;
namespace SEP490_G161_Fall2025_HRMS_FE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ========================
            // Đăng ký các service
            // ========================
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient();

            builder.Services.AddScoped<ApiClient>();



            builder.Services.AddHttpClient("HRMSApi", (serviceProvider, client) =>
			{
				var configuration = serviceProvider.GetRequiredService<IConfiguration>();
				var baseUrl = configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
				client.BaseAddress = new Uri(baseUrl.EndsWith("/") ? baseUrl + "api/" : baseUrl + "/api/");
			});
			builder.Services.AddHttpContextAccessor();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            })
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // Lấy token từ session (hoặc cookie nếu muốn)
                        var token = context.HttpContext.Session.GetString("JwtToken");
                        if (!string.IsNullOrEmpty(token))
                        {
                            context.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "HRMS",
                    ValidateAudience = true,
                    ValidAudience = "HRMSClients",
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
                    ValidateIssuerSigningKey = true
                };
            });


            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(45);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // ========================
            // Build app
            // ========================
            var app = builder.Build();

            // ========================
            // Cấu hình pipeline
            // ========================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            // Middleware xử lý token và redirect
            app.UseMiddleware<ApiAuthMiddleware>();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();

        }
    }
}
