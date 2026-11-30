using dotenv.net;
using Microsoft.AspNetCore.Http.Features;
using CrewlyAPI.Shared.Extensions;
using CrewlyAPI.Shared.Hubs;
using CrewlyAPI.Shared.Middlewares;
using CrewlyAPI.Shared.Services.Maintenance;

var envPath = File.Exists(".env") ? ".env" : "../.env"; // because the docker on build not found the .env file
DotEnv.Load(options: new DotEnvOptions(envFilePaths: [ envPath ])); // load dotenv file

var builder = WebApplication.CreateBuilder(args);

builder.AddCustomLogging();

builder.SetForwardedHeaders();

// cors policy
if (!builder.Environment.IsDevelopment())
{
    if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APP_URL"))) 
        throw new Exception("[Error] -> APP_URL enviroment variable is not set.");

    if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APP_CONTROLPANEL_URL")))
        throw new Exception("[Error] -> APP_CONTROLPANEL_URL enviroment variable is not set.");
}

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEV_DOMAIN")))
    throw new Exception("[Error] -> DEV_DOMAIN enviroment variable is not set.");

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("JWT_SECRET")))
    throw new Exception("[Error] -> JWT_SECRET enviroment variable is not set.");

builder.AddCustomCors();
builder.AddCustomSwagger();
builder.AddApplicationServices();
builder.AddHostedServices();
builder.AddCustomRateLimiting();
builder.AddJwtAuthentication();
builder.AddCustomFirebase();

builder.AddRedisCache();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<MaintenanceService>();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024;
});

builder.Services.AddSignalR();

var app = builder.Build();

app.UseForwardedHeaders();

app.UseCustomRequestLogging();
app.UseExceptionHandler();

app.UseCustomStaticFiles();
app.UseCors("AllowedOrigins");
if (!app.Environment.IsDevelopment())
{
    app.UseRateLimiter();
}

app.MapHub<GlobalHub>("/hubs/global").RequireAuthorization();

await app.ApplyDatabaseMigrationsAsync();
await app.CheckDatabaseConnectionAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CrewlyAPI v1");
        c.InjectJavascript("/swagger-custom.js");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<MaintenanceMiddleware>();

app.UseAntiforgery();

app.MapAllEndpoints();

app.Run();
