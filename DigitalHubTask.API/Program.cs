using DigitalHubTask.API.Extensions;
using DigitalHubTask.Application;
using DigitalHubTask.Infrastructure;
using DigitalHubTask.Presistence;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    options.SerializerSettings.Converters.Add(new StringEnumConverter
    {
        NamingStrategy = new DefaultNamingStrategy(),
        AllowIntegerValues = false
    });
});

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

builder.Services.AddApiServices();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJWTAuthentication(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/DigitalHubTask/swagger.json", "Digital Hub Task API");
        c.RoutePrefix = "swagger";
        c.DocExpansion(DocExpansion.None);
        c.DisplayRequestDuration();
        c.ConfigObject.AdditionalItems["persistAuthorization"] = true;
    });
}

app.MapHealthChecks("/health");

await app.DatabaseInitialize();
app.AddHangfireDashboard();

app.UseExceptionHandler(_ => { });

app.UseCors("AllowAll");

app.UseCookiePolicy();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

//app.UseHttpsRedirection();

app.MapControllers();

app.Run();
