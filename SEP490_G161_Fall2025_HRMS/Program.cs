using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OfficeOpenXml;
using SEP490_G161_Fall2025_HRMS.AI;
using SEP490_G161_Fall2025_HRMS.Authorization;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Interfaces.Services;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Repositories;
using SEP490_G161_Fall2025_HRMS.Services;
using SEP490_G161_Fall2025_HRMS.Services.AI;
using System.Text;
namespace SEP490_G161_Fall2025_HRMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================================
            // 1️⃣ Database + Background service
            // ==========================================================
            builder.Services.AddDbContext<HrmContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));
            builder.Services.AddHostedService<DailyAttendanceService>();
            builder.Services.Configure<GeminiConfig>(
                builder.Configuration.GetSection("GeminiConfig")
            );
            builder.Services.Configure<GeminiConfig>("Gemini2Config", builder.Configuration.GetSection("Gemini2Config"));
            builder.Services.Configure<CloudinarySettings>(
                builder.Configuration.GetSection("Cloudinary"));

            builder.Services.AddHttpClient<GeminiService>();
            builder.Services.AddHttpClient("InternalApiClient");
            builder.Services.AddHttpClient<IGeminiDocumentService, GeminiDocumentService>();
            builder.Services.AddHttpContextAccessor();
            // ==========================================================
            // 2️⃣ Dependency Injection
            // ==========================================================
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            builder.Services.AddSingleton<IFaceEmbeddingService, FaceEmbeddingService>();
            builder.Services.AddScoped<INotificationsRepository, NotificationsRepository>();
            builder.Services.AddScoped<IGroupRepository, GroupRepository>();
            builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
            builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicPermissionPolicyProvider>();
            builder.Services.AddScoped<IOvertimeRequestRepository, OvertimeRequestRepository>();
            builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
            builder.Services.AddScoped<IPermissionRepsitory, PermissionRepsitory>();
            builder.Services.AddSingleton<AiEndpointService>();
            builder.Services.AddTransient<AiAgentService>();
            builder.Services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
			builder.Services.AddScoped<IOvertimeRecordRepository, OvertimeRecordRepository>();
			builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
			builder.Services.AddScoped<IHolidaysRepository, HolidaysRepository>();
			builder.Services.AddScoped<IHolidaysService, HolidaysService>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IEmployeeRawRepository, EmployeeRawRepository>();
            builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();
            builder.Services.AddScoped<IAuditLogService, AuditLogService>();
            builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            builder.Services.AddScoped<IEmployeeSummaryWorkUnitsRepository, EmployeeSummaryWorkUnitsRepository>();
            builder.Services.AddScoped<IDepartmentSummaryWorkUnitsRepository, DepartmentSummaryWorkUnitsRepository>();
            builder.Services.AddScoped<IEmployeeCertificationRepository, EmployeeCertificationRepository>();
            builder.Services.AddScoped<IEmployeeCertificationRawRepository, EmployeeCertificationRawRepository>();
            builder.Services.AddScoped<INotificationsRepository, NotificationsRepository>();
            builder.Services.AddHostedService<NotificationBackgroundService>();
            builder.Services.AddHostedService<ResetLeaveDaysBackgroundService>();
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddScoped<EmailHelper>();
            





            builder.Services.AddScoped<IHelpDeskRepository, HelpDeskRepository>();


            // ==========================================================
            // 3️⃣ CORS – Cho phép frontend MVC (https://localhost:7275)
            // ==========================================================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("https://hrmsystem.site", "https://www.hrmsystem.site", "https://hrm-system.site", "https://www.hrm-system.site", "https://api.hrmsystem.site", "https://localhost:7275", "https://localhost:7195")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            // ==========================================================
            // 4️⃣ Controllers + JSON options
            // ==========================================================
            builder.Services.AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.ReferenceHandler =
                        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    opt.JsonSerializerOptions.WriteIndented = true;
                });

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                // options.DefaultSignInScheme bỏ đi hoặc cũng đặt JwtBearerDefaults.AuthenticationScheme
            })
            // COOKIE (nếu vẫn cần cho web)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = "/api/Users/login";
                options.AccessDeniedPath = "/forbidden";
                options.Events.OnRedirectToLogin = ctx =>
                {
                    ctx.Response.StatusCode = 401;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = ctx =>
                {
                    ctx.Response.StatusCode = 403;
                    return Task.CompletedTask;
                };

                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            })
            // JWT
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                var jwtSettings = builder.Configuration.GetSection("Jwt");
                var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        var token = ctx.Request.Headers["Authorization"].FirstOrDefault();
                        if (!string.IsNullOrEmpty(token))
                        {
                            // Nếu token không bắt đầu bằng Bearer, tự thêm vào
                            if (!token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                                token = "Bearer " + token;
                            ctx.Token = token.Substring("Bearer ".Length).Trim();
                        }
                        return Task.CompletedTask;
                    }
                };
            });


            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddAuthorization();

            // ==========================================================
            // 6️⃣ Swagger
            // ==========================================================
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "Nhập token JWT (không cần Bearer)",
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
            });

            // ==========================================================
            // 7️⃣ Build app
            // ==========================================================
            var app = builder.Build();
            Console.WriteLine("ASPNETCORE_ENVIRONMENT = " + app.Environment.EnvironmentName);

            // ==========================================================
            // 8️⃣ Middleware pipeline
            // ==========================================================
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            if (app.Environment.IsDevelopment())
            {

                app.UseHttpsRedirection();
            }


            app.UseRouting();
            // 🚀 Bắt buộc: Cho phép CORS trước Authentication
            app.UseCors("AllowFrontend");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // ==========================================================
            // 9️⃣ Khởi tạo Attendance tự động
            // ==========================================================
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
               

                // Code tạo dữ liệu chấm công mẫu
                try
                {
                    var attendanceRepo = services.GetRequiredService<IAttendanceRepository>();
                    attendanceRepo.CreateTodayAttendanceForAllAsync().Wait();
                }
                catch { }
            }


            app.Run();
        }
    }
}
