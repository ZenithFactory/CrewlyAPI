using System.Security.Claims;

namespace CrewlyAPI.Modules.Logs;

public static class LogEndpoints
{
    public static void MapLogEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/logs").WithTags("Logs");

        group.MapGet("/{date}", async (string date, ClaimsPrincipal user, ILogService service) => 
        {
            var content = await service.GetLogAsync(date, user);

            return Results.Text(content, "text/plain");
        })
        .RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, ILogService service) =>
            {
                var logs = service.GetLogsAsync(user);

                return Results.Ok(new { dates = logs });
            })
        .RequireAuthorization();
    }
}