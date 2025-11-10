using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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

            // Cho phép sử dụng IHttpClientFactory (bắt buộc nếu dùng HttpClient)
            builder.Services.AddHttpClient();
			builder.Services.AddHttpClient("HRMSApi", client =>
			{
				client.BaseAddress = new Uri("https://localhost:7193/api/");
			});
			builder.Services.AddHttpContextAccessor();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });
            // Cho phép dùng Session để lưu thông tin đăng nhập
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(45); // timeout session
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // ========================
            // Cấu hình pipeline
            // ========================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Kích hoạt session
            app.UseSession();
            app.UseAuthentication();
            // Cho phép xác thực/ủy quyền (nếu có)
            app.UseAuthorization();

            // Cấu hình route mặc định
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
