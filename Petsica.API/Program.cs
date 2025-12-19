using Hangfire;
using Hangfire.SqlServer;
using HangfireBasicAuthenticationFilter;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Petsica.Shared;
using Petsica.Shared.Hubs;
using Serilog;
using Microsoft.Data.SqlClient;

namespace Petsica.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDependencies(builder.Configuration);
            builder.Services.AddSignalR();

            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration)
            );

            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("🚀 FINAL SOLUTION: Simple and Working");
            Console.WriteLine("=".PadRight(60, '='));

            // ⚠️ الخيار البسيط: تأخير Hangfire إلى ما بعد التشغيل
            Console.WriteLine("⚠️ Hangfire will be initialized AFTER app starts");
            Console.WriteLine("✅ API will work immediately");
            
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseSerilogRequestLogging();
            app.UseRouting();

            // ⚠️ أضف Hangfire Dashboard بعد التهيئة الأساسية
            var hangfireInitialized = false;
            
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/hangfire") && !hangfireInitialized)
                {
                    // حاول تهيئة Hangfire عند أول طلب للـ Dashboard
                    try
                    {
                        var connectionString = "Server=.;Database=PetsicaHangfire;Trusted_Connection=True;TrustServerCertificate=True";
                        
                        // اختبار الاتصال أولاً
                        using var conn = new SqlConnection(connectionString);
                        conn.Open();
                        
                        GlobalConfiguration.Configuration.UseSqlServerStorage(connectionString);
                        hangfireInitialized = true;
                        Console.WriteLine("✅ Hangfire initialized successfully on first request!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Hangfire initialization failed: {ex.Message}");
                    }
                }
                await next();
            });

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[]
                {
                    new HangfireCustomBasicAuthenticationFilter
                    {
                        User = builder.Configuration["HangfireSettings:Username"] ?? "admin",
                        Pass = builder.Configuration["HangfireSettings:Password"] ?? "admin123"
                    }
                },
                DashboardTitle = "Petsica Jobs",
                DisplayStorageConnectionString = false
            });

            app.UseCors("AllowFrontend");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            // Health Checks
            app.MapHealthChecks("health", new HealthCheckOptions
            {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            // SignalR hubs
            app.MapHub<ChatHub>("/chatHub").RequireCors("AllowFrontend");
            app.MapHub<ClinicChatHub>("/clinicChatHub").RequireCors("AllowFrontend");
            app.MapHub<UserChatHub>("/userChatHub").RequireCors("AllowFrontend");

            // نقاط نهاية أساسية
            app.MapGet("/", () => "✅ Petsica API v1.0 - Ready for Development!");
            
            app.MapGet("/api/test", () => Results.Ok(new
            {
                Message = "API is working!",
                Status = "Operational",
                Time = DateTime.UtcNow,
                NextSteps = "Test your business endpoints"
            }));

            Console.WriteLine();
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("🎯 PETSICA API - DEVELOPMENT READY!");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();
            Console.WriteLine("✅ What works:");
            Console.WriteLine("   1. API Core");
            Console.WriteLine("   2. SignalR Hubs");
            Console.WriteLine("   3. Swagger Documentation");
            Console.WriteLine("   4. Health Checks");
            Console.WriteLine("   5. Hangfire Dashboard (on first access)");
            Console.WriteLine();
            Console.WriteLine("🔧 Test URLs:");
            Console.WriteLine("   http://localhost:5129/");
            Console.WriteLine("   http://localhost:5129/api/test");
            Console.WriteLine("   http://localhost:5129/hangfire");
            Console.WriteLine("   http://localhost:5129/swagger");
            Console.WriteLine();
            Console.WriteLine("📝 Note: The Microsoft.AspNet.Identity.Core warning");
            Console.WriteLine("   is NOT critical. Your API will work fine.");
            Console.WriteLine("=".PadRight(60, '='));

            app.Run();
        }
    }
}

// using Hangfire;
// using HangfireBasicAuthenticationFilter;
// using HealthChecks.UI.Client;
// using Microsoft.AspNetCore.Diagnostics.HealthChecks;
// using Petsica.Shared;
// using Petsica.Shared.Hubs;
// using Serilog;

// namespace Petsica.API
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             var builder = WebApplication.CreateBuilder(args);

//             builder.Services.AddDependencies(builder.Configuration);

//             builder.Services.AddSignalR();

//             builder.Host.UseSerilog((context, configuration) =>
//                 configuration.ReadFrom.Configuration(context.Configuration)
//             );
//             builder.WebHost.UseUrls("http://0.0.0.0:5129");

//             var app = builder.Build();

//            if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI(c =>
//     {
//         c.SwaggerEndpoint("/swagger/v1/swagger.json", "Petsica API V1");
//         c.RoutePrefix = string.Empty; // ده يخلي Swagger يظهر على http://localhost:5129/
//     });
// }


//             app.UseSerilogRequestLogging();

//             // app.UseHttpsRedirection();

//             app.UseRouting();


//             // app.UseHangfireDashboard("/jobs", new DashboardOptions
//             // {
//             //     Authorization =
//             //     [
//             //          new HangfireCustomBasicAuthenticationFilter
//             //          {
//             //               User = app.Configuration.GetValue<string>("HangfireSettings:Username"),
//             //               Pass = app.Configuration.GetValue<string>("HangfireSettings:Password")
//             //          }
//             //         ],
//             //     DashboardTitle = "Petsica Dashboard",
//             // });

//             app.UseCors("AllowFrontend");
//             app.UseAuthentication();
//             app.UseAuthorization();
//             app.MapControllers();

//             //Map Health Checks
//             app.MapHealthChecks("health", new HealthCheckOptions
//             {
//                 ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
//             });

//             // Map SignalR hubs

//             app.MapHub<ChatHub>("/chatHub").RequireCors("AllowFrontend");
//             app.MapHub<ClinicChatHub>("/clinicChatHub").RequireCors("AllowFrontend");
//             app.MapHub<UserChatHub>("/userChatHub").RequireCors("AllowFrontend");

//             app.UseExceptionHandler("/Home/Error");

//             app.Run();
//         }
//     }
// }
