using System.Security.Claims;

namespace CrewlyAPI.Modules.Ad;

public static class AdEndpoints
{
    public static void MapAdEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/ad").WithTags("Ad").RequireAuthorization();

        group.MapGet("/reward", async (ClaimsPrincipal user, IAdService service) =>
        {
            var ad = await service.StartRewardAsync(user);

            return Results.Ok(new
            {
                success = true,
                ad
            });
        });

        group.MapPost("/reward/verify", async (ClaimsPrincipal user, IAdService service) =>
        {
            var rewarded = await service.VerifyRewardAsync(user);
            
            return Results.Ok(new
            {
                success = true,
                rewarded
            });
        });
    }
}