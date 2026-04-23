using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Infrastructure.Auth;
using DigitalHubTask.Infrastructure.BackgroundJobs;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DigitalHubTask.Infrastructure
{
    public static class InfrastrucutreServiceCollectionExtension
    {

        public static void AddInfrastructure(this IServiceCollection services, IConfiguration Configuration)
        {
            ResloveDependices(services);
            ConfigureJWT(services, Configuration);
            //AddJWTAuthentication(services, Configuration);
            ConfigureHangfire(services, Configuration);
        }

        private static void ResloveDependices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IAuditLogJobService, AuditLogJobService>();
        }
        private static void ConfigureJWT(IServiceCollection services, IConfiguration Configuration)
        {
            // Map JWT Helper Class to JWT in appsettings
            services.Configure<JWT>(Configuration.GetSection("JWT"));

            // Registering JWT Service
            services.AddScoped<IJWTService, JWTService>();
        }

        public static void AddJWTAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })

                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.SaveToken = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = configuration["JWT:Issuer"],
                        ValidAudience = configuration["JWT:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"])),
                        ClockSkew = TimeSpan.Zero // TODO : ClockSkew is Optional!
                    };

                    // Events for Debugging
                    o.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            Console.WriteLine("Token validated successfully");
                            return Task.CompletedTask;
                        },
                        OnMessageReceived = context =>
                        {
                            //var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

                            //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                            //{
                            //    context.Token = authHeader.Substring("Bearer ".Length);
                            //}
                            Console.WriteLine($"Token received: {context.Token?.Substring(0, 20)}...");
                            return Task.CompletedTask;
                        }
                    };
                });
            services.AddAuthorization();
        }

        private static void ConfigureHangfire(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddScoped<IBackgroundJobService, HangfireService>();

            services.AddHangfire(config =>
                config.UseSqlServerStorage(Configuration.GetConnectionString("DefaultConnection")));
            services.AddHangfireServer();
        }

        public static void AddHangfireDashboard(this IApplicationBuilder app)
        {
            app.UseHangfireDashboard();
        }
    }
}
