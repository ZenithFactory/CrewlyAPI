using System.Text;
using System.Threading.RateLimiting;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using CrewlyAPI.Data;
using CrewlyAPI.Modules.Ad;
using CrewlyAPI.Modules.Ad.Storage;
using CrewlyAPI.Modules.Auth;
using CrewlyAPI.Modules.DiscordServer;
using CrewlyAPI.Modules.Games;
using CrewlyAPI.Modules.GameServer;
using CrewlyAPI.Modules.Logs;
using CrewlyAPI.Modules.Notifications;
using CrewlyAPI.Modules.Post;
using CrewlyAPI.Modules.Shop;
using CrewlyAPI.Modules.Tags;
using CrewlyAPI.Modules.Users;
using CrewlyAPI.Shared.Handlers;
using CrewlyAPI.Shared.Services.Blup;
using CrewlyAPI.Shared.Services.Email;
using CrewlyAPI.Shared.Services.Feed;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.GameStatistics;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Services.Redis;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Services.UserInterest;
using CrewlyAPI.Shared.Workers;
using Serilog;

namespace CrewlyAPI.Shared.Extensions;

public static class ServiceExtensions
{
    public static void AddCustomCors(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowedOrigins", policy =>
            {
                List<string> origins = [];

                if (!builder.Environment.IsDevelopment())
                {
                    origins.AddRange(Environment.GetEnvironmentVariable("APP_URL")!, Environment.GetEnvironmentVariable("APP_CONTROLPANEL_URL")!);
                }

                if (builder.Environment.IsDevelopment())
                {
                    origins.AddRange(Enumerable.Range(5170, 11).Select(port => $"http://localhost:{port}"));
                    origins.AddRange(Enumerable.Range(1, 10).Select(i => $"https://dev{i}.{Environment.GetEnvironmentVariable("DEV_DOMAIN")!}"));
                    origins.AddRange(Enumerable.Range(1, 10).Select(i => $"https://controlpanel.dev{i}.{Environment.GetEnvironmentVariable("DEV_DOMAIN")!}"));
                    origins.AddRange(Enumerable.Range(1, 10).Select(i => $"https://test{i}.{Environment.GetEnvironmentVariable("DEV_DOMAIN")!}"));
                    origins.AddRange(Enumerable.Range(1, 10).Select(i => $"https://controlpanel.test{i}.{Environment.GetEnvironmentVariable("DEV_DOMAIN")!}"));
                    origins.Add($"https://uat.{Environment.GetEnvironmentVariable("DEV_DOMAIN")}");
                    origins.Add($"https://controlpanel.uat.{Environment.GetEnvironmentVariable("DEV_DOMAIN")}");
                }

                policy
                    .WithOrigins(origins.ToArray())
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    public static void AddCustomSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options => // API now read string instead of enum
        {
            options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        });
        
        builder.Services.AddSwaggerGen(c =>
        {
            c.UseInlineDefinitionsForEnums();

            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = Microsoft.OpenApi.ParameterLocation.Header,
                Description = "Add JWT token"
            });
            
            c.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document),
                    []
                }
            });

            c.CustomSchemaIds(type => type.FullName);
        });
    }

    public static void AddApplicationServices(this WebApplicationBuilder builder)
    {
        // database connection
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                $"Host={Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost"};" +
                $"Port={Environment.GetEnvironmentVariable("DB_PORT") ?? "5433"};" +
                $"Database={Environment.GetEnvironmentVariable("DB_NAME") ?? "crewly"};" +
                $"Username={Environment.GetEnvironmentVariable("DB_USER") ?? "postgres"};" +
                $"Password={Environment.GetEnvironmentVariable("DB_PASS") ?? "jelszo1234"};"
            ));

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        builder.Services.AddValidation();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddHttpClient();
        builder.Services.AddMemoryCache();

        builder.Services.AddHostedService<NotificaionCleanupBackgroundService>();
        
        builder.Services.AddScoped<IFileService, FileService>();
        builder.Services.AddScoped<IMailService, MailService>();
        builder.Services.AddScoped<IBlupService, BlupService>();
        builder.Services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();
        builder.Services.AddScoped<INotificationInternalService, NotificationInternalService>();
        
        builder.Services.AddScoped<ILogService, LogService>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IPostService, PostService>();
        builder.Services.AddScoped<IGameServerService, GameServerService>();
        builder.Services.AddScoped<IDiscordServerService, DiscordServerService>();
        builder.Services.AddScoped<IAdService, AdService>();
        builder.Services.AddScoped<ShopService>();
        builder.Services.AddScoped<ITagService, TagService>();
        builder.Services.AddScoped<IGamesService, GamesService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IUserInterestService, UserInterestService>();
        builder.Services.AddScoped<IFeedService, FeedService>();

        builder.Services.AddSingleton<GameStatisticsService>();

        builder.Services.AddSingleton<TokenService>();

        builder.Services.AddSingleton<RewardSessionStore>();
        
        builder.Services.AddHttpClient();
    }

    public static void AddCustomRateLimiting(this WebApplicationBuilder builder)
    {
        builder.Services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

            options.AddPolicy("strict", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(10),
                        QueueLimit = 0
                    }));

            options.RejectionStatusCode = 429;
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = 429;
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "TOO_MANY_REQUESTS"
                }, token);
            };
        });
    }

    public static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        // JWT authentication
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET")!))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });
        builder.Services.AddAntiforgery();
        builder.Services.AddAuthorization();
    }
    
    public static void AddCustomLogging(this WebApplicationBuilder builder)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Routing", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Authorization", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.StaticFiles", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.IdentityModel", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Mvc", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Authentication", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Http.Result", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore.Cors", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Warning)
            .WriteTo.Console(outputTemplate: "[{Level:u3}] {Timestamp:yyyy-MM-dd HH:mm:ss} {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: "Logs/log-.txt",
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Level:u3}] {Timestamp:yyyy-MM-dd HH:mm:ss} {Message:lj}{NewLine}{Exception}"
            )
            .CreateLogger();

        builder.Host.UseSerilog();
    }
    
    public static void UseCustomRequestLogging(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate = "[REQ] {RequestMethod} {RequestPath} -> {StatusCode} ({Elapsed:0.0}ms)";
            options.GetLevel = (httpContext, elapsed, ex) =>
            {
                if (ex != null || httpContext.Response.StatusCode >= 500)
                    return Serilog.Events.LogEventLevel.Error;
                if (httpContext.Response.StatusCode >= 400)
                    return Serilog.Events.LogEventLevel.Warning;
                return Serilog.Events.LogEventLevel.Information;
            };
        });
    }

    public static void UseCustomStaticFiles(this WebApplication app)
    {
        // enable public directory
        var publicPath = Path.Combine(Directory.GetCurrentDirectory(), "Public");

        if (!Directory.Exists(publicPath))
            Directory.CreateDirectory(publicPath);
        
        app.UseStaticFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(publicPath),
            RequestPath = "/public"
        });
    }

    public static void AddCustomFirebase(this WebApplicationBuilder builder)
    {
        var firebaseJson = Environment.GetEnvironmentVariable("FIREBASE_CREDENTIALS");

        if (string.IsNullOrEmpty(firebaseJson))
            throw new InvalidOperationException("[ERROR] -> FIREBASE_CREDENTIALS environment variable is not set.");
        
        firebaseJson = firebaseJson.Trim('\'', '"');

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(firebaseJson));
        var serviceAccountCredential = CredentialFactory.FromStream<ServiceAccountCredential>(stream);

        FirebaseApp.Create(new AppOptions
        {
            Credential = serviceAccountCredential.ToGoogleCredential()
        });
    }

    public static async Task ApplyDatabaseMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            var pendingMigartions = await db.Database.GetPendingMigrationsAsync();

            if (pendingMigartions.Any())
            {
                await db.Database.MigrateAsync();
                Console.WriteLine("[Info] -> Database migrations applied successfully.");
            }
            else
            {
                Console.WriteLine("[Info] -> Database is already up to date.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[Error] -> Database migration failed.");
            Console.WriteLine(ex.ToString());
            Environment.Exit(1);
        }
    }

    public static async Task CheckDatabaseConnectionAsync(this WebApplication app)
    {
        // database connection check
        using (var scope = app.Services.CreateScope()) // create a scope for db connection checking
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); // get AppDbContext from scope
            try
            {
                await db.Database.OpenConnectionAsync(); // open db connection
                await db.Database.CloseConnectionAsync(); // close db connection
                Console.WriteLine("[Info] -> Database connection successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] -> Database connection failed.");
                Console.WriteLine(ex.ToString());
                Environment.Exit(1); // close app, because it can't work without db
            }

            var cache = scope.ServiceProvider.GetRequiredService<IDistributedCache>();
            try
            {
                await cache.SetStringAsync("__healthcheck__", "ok", new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1)
                });
                Console.WriteLine("[Info] -> Redis connection successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] -> Redis connection failed.");
                Console.WriteLine(ex.ToString());
                Environment.Exit(1);
            }
        }
    }

    public static void MapAllEndpoints(this WebApplication app)
    {
        app.MapGet("/", () => Results.Ok()).AllowAnonymous();
        app.MapAuthEndpoints();
        app.MapUserEndpoints();
        app.MapPostEndpoints();
        app.MapDiscordServerEndpoints();
        app.MapGameServerEndpoints();
        app.MapAdEndpoints();
        app.MapLogEndpoints();
        app.MapShopEndpoints();
        app.MapTagEndpoints();
        app.MapGamesEndpoints();
        app.MapNotificationEndpoints();
    }

    public static void AddRedisCache(this WebApplicationBuilder builder)
    {
        var host = Environment.GetEnvironmentVariable("REDIS_HOST") ?? "localhost";
        var port = Environment.GetEnvironmentVariable("REDIS_PORT") ?? "6379";

        var connectionString = $"{host}:{port}";

        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = connectionString;
            options.InstanceName = "Crewly_";
        });

        builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
    }

    public static void AddHostedServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddHostedService<PostScoreWorker>();
    }

    public static void SetForwardedHeaders(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }
}