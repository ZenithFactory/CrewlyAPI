using CrewlyAPI.Data;
using CrewlyAPI.Shared.Services.Maintenance;
using CrewlyAPI.Shared.Services.Token;

namespace CrewlyAPI.Shared.Middlewares;

public class MaintenanceMiddleware
{
    private readonly RequestDelegate _next;

    public MaintenanceMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, MaintenanceService maintenanceService, TokenService tokenService, AppDbContext db)
    {
        var status = await maintenanceService.GetStatusAsync();

        if (status.IsInMaintenance)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            if (path.StartsWith("/auth/login") ||
                path.StartsWith("/auth/authenticate") ||
                path.StartsWith("/auth/refresh") ||
                path.StartsWith("/public"))
            {
                await _next(context);
                return;
            }

            var tokenUser = tokenService.GetClaimsFromToken(context.Request.Headers.Authorization.ToString());

            if (tokenUser != null)
            {
                if (tokenUser.Moderator == true)
                {
                    await _next(context);
                    return;
                }
            }

            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                success = false,
                isMaintenance = true,
                maintenanceEnd = status.MaintenanceEnd
            });
            return;
        }

        await _next(context);
    }
}