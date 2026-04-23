using DigitalHubTask.API.Infrastructure;
using DigitalHubTask.Application.UseCases.Auth.Login;
using FluentValidation;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;
using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
namespace DigitalHubTask.API.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static void AddApiServices(this IServiceCollection services)
        {
            AddSwaggerGenWithAuth(services);
            AddExceptionHanlders(services);
            AddRateLimiting(services);
        }

        public static void AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (ctx, token) =>
                {
                    ctx.HttpContext.Response.ContentType = "application/problem+json";
                    if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        ctx.HttpContext.Response.Headers.RetryAfter =
                            ((int)retryAfter.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo);

                    await ctx.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Type = "https://tools.ietf.org/html/rfc6585#section-4",
                        Title = "Too Many Requests",
                        Status = StatusCodes.Status429TooManyRequests,
                        Detail = "You have exceeded the allowed request rate. Please try again later."
                    }, token);
                };

                // Global limiter — 100 req/min per user (or IP when anonymous)
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: GetPartitionKey(ctx),
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 100,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }));

                // "auth" policy — 5 req/min per IP (unauthenticated callers)
                options.AddFixedWindowLimiter("auth", o =>
                {
                    o.PermitLimit = 5;
                    o.Window = TimeSpan.FromMinutes(1);
                    o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    o.QueueLimit = 0;
                });

                // "strict" policy — 10 req/min per user/IP (sensitive writes)
                options.AddFixedWindowLimiter("strict", o =>
                {
                    o.PermitLimit = 10;
                    o.Window = TimeSpan.FromMinutes(1);
                    o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    o.QueueLimit = 0;
                });
            });
        }

        private static string GetPartitionKey(HttpContext ctx)
        {
            var userId = ctx.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
                return $"user:{userId}";
            return $"ip:{ctx.Connection.RemoteIpAddress}";
        }
        private static void AddSwaggerGenWithAuth(IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>();
            services.AddFluentValidationRulesToSwagger();

            services.AddSwaggerGen(o =>
            {
                o.SwaggerDoc("DigitalHubTask", new OpenApiInfo { Title = "Digital Hub Task APIs", Version = "v1" });

                o.SchemaFilter<EnumSchemaFilter>();

                o.UseAllOfToExtendReferenceSchemas();

                o.DocInclusionPredicate((docName, apiDesc) =>
                {
                    var groupName = apiDesc.GroupName ?? "";
                    return docName == groupName;
                });

                o.CustomSchemaIds(id => id.FullName!.Replace('+', '-'));

                o.UseInlineDefinitionsForEnums();


                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter your JWT token (without 'Bearer ' prefix)",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT"
                };
                o.AddSecurityDefinition("Bearer", securityScheme);

                o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });

            });

            services.AddEndpointsApiExplorer();
        }

        private static void AddExceptionHanlders(IServiceCollection services)
        {
            services.AddExceptionHandler<ValidationExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();
        }
    }
}
