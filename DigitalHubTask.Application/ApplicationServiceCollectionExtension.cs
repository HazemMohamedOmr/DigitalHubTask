using DigitalHubTask.Application.Abstractions.Services;
using DigitalHubTask.Application.Common.Behaviours;
using DigitalHubTask.Application.Common.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DigitalHubTask.Application
{
    public static class ApplicationServiceCollectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
            ResolveDependencies(services);
            AddMediator(services);
            AddFluentValidation(services);
        }
        private static void ResolveDependencies(IServiceCollection services)
        {
            services.AddScoped<IJWTTokenService, JWTTokenService>();
        }
        private static void AddMediator(IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());

                cfg.AddOpenBehavior(typeof(ValidationPipelineBehaviour<,>));
            });
        }
        private static void AddFluentValidation(IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
