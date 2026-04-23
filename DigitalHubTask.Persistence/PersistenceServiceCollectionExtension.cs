using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Presistence.Data;
using DigitalHubTask.Presistence.DbInitializer;
using DigitalHubTask.Presistence.Interceptors;
using DigitalHubTask.Presistence.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DigitalHubTask.Presistence
{
    public static class PersistenceServiceCollectionExtension
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            ConfigureDatabase(services, configuration);
            ConfigureIdentity(services);
            ResolveDependencies(services);
        }
        private static void ResolveDependencies(IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
        public static void ConfigureDatabase(IServiceCollection service, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            service.AddScoped<EntitySaveChangesInterceptor>();
            service.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
            {
                var interceptor = serviceProvider.GetRequiredService<EntitySaveChangesInterceptor>();

                options.UseSqlServer(connectionString)
                .AddInterceptors(interceptor);
            });
        }
        public static void ConfigureIdentity(IServiceCollection service)
        {
            service.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 1;
                options.Password.RequiredUniqueChars = 0;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

        }
        public static async Task DatabaseInitialize(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;

            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await DbInitialize.InitializeRoles(roleManager);

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            await DbInitialize.InitializeDefaultUsers(userManager, configuration);

            await DbInitialize.InitializeCourses(context);
        }
    }
}
