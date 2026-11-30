using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CrewlyAPI.Modules.DiscordServer.Requests;
using CrewlyAPI.Shared.Services.Blup;
using CrewlyAPI.Shared.Services.Blup.Requests;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.DiscordServer;

public static class DiscordServerEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapDiscordServerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/discordServer").WithTags("DiscordServer");

        group.MapGet("/", async (
            IDiscordServerService service,
            ClaimsPrincipal user,
            [Required] int page = 1) 
            => Results.Ok(new
            {
                success = true,
                servers = await service.GetDiscordServersAsync(page, user)
            }))
            .AllowAnonymous();

        group.MapGet("/{id:int}", async (
            int id,
            IDiscordServerService service,
            ClaimsPrincipal user) 
            => Results.Ok(new
            {
                success = true,
                server = await service.GetDiscordServerByIdAsync(id, user)
            }))
            .AllowAnonymous();

        group.MapGet("/categories", async (IDiscordServerService service)
            => Results.Ok(new
            {
                success = true,
                categories = await service.GetDiscordServerCategoriesAsync()
            })).AllowAnonymous();

        group.MapPost("/", async (
                    CreateDiscordServerRequest request,
                    IDiscordServerService service,
                    ClaimsPrincipal user)
                =>
            {
                await service.CreateDiscordServerAsync(request, user);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.SUCCESSFULLY_CREATED_DISCORD_SERVER
                });
            })
            .RequireAuthorization();

        group.MapPatch("/{id:int}", async (
                    UpdateDiscordServerRequest request,
                    IDiscordServerService service,
                    ClaimsPrincipal user,
                    int id)
                =>
            {
                await service.UpdateDiscordServerAsync(request, user, id);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.SUCCESSFULLY_UPDATED
                });
            })
            .RequireAuthorization();

        group.MapPost("/{id:int}/uploadBanner", async (
            int id,
            IFormFile file,
            IDiscordServerService service,
            ClaimsPrincipal user) 
            => Results.Ok(new
            {
                success = true,
                path = await service.UploadDiscordServerBannerAsync(id, file, user)
            }))
            .DisableAntiforgery()
            .RequireAuthorization();

        group.MapDelete("/{id:int}", async (
                int id,
                IDiscordServerService service,
                ClaimsPrincipal user)
            =>
        {
            await service.DeleteDiscordServerAsync(id, user);

            return Results.NoContent();
        });

        group.MapPost("/{id:int}/giveBlup", async (
            int id,
            GiveBlupRequest request,
            IBlupService service,
            HttpContext context) 
            => await service.GiveBlupToDiscordServerAsync(id, request, context.Request.Headers.Authorization.ToString()))
            .RequireAuthorization();

        group.MapPost("/{id:int}/rate", async (
                    int id,
                    IDiscordServerService service,
                    RateDiscordServerRequest request,
                    ClaimsPrincipal user)
                =>
            {
                await service.RateDiscordServerAsync(request, id, user);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.SUCCESSFULLY_RATED_DISCORD_SERVER
                });
            })
            .RequireAuthorization();

        group.MapDelete("/{rateId:int}/rate", async (
            int rateId,
            IDiscordServerService service,
            ClaimsPrincipal user
        ) =>
        {
            await service.DeleteRatingAsync(rateId, user);

            return Results.Ok(new { success = true });
        })
        .RequireAuthorization();

        group.MapPatch("/rating/{rateId:int}/like", async (
            int rateId,
            IDiscordServerService service,
            ClaimsPrincipal user
            ) => Results.Ok(new
            {
                success = true,
                liked = await service.ToggleRatingLikeAsync(rateId, user)
            }))
            .RequireAuthorization();
        
        group.MapGet("/{id:int}/styles", async (
                    int id, 
                    IDiscordServerService service, 
                    ClaimsPrincipal user) =>
                Results.Ok(new
                {
                    success = true,
                    styles = await service.GetDiscordServerStylesAsync(id, user)
                }))
            .RequireAuthorization();

        group.MapPost("/{id:int}/styles/{purchaseId:int}/toggle", async (
                    int id, 
                    int purchaseId, 
                    IDiscordServerService service, 
                    ClaimsPrincipal user) =>
                Results.Ok(new
                {
                    success = true,
                    isActive = await service.ToggleDiscordServerStyleAsync(id, purchaseId, user)
                }))
            .RequireAuthorization();

        group.MapGet("/{id:int}/grid", async (
            int id,
            IDiscordServerService service) => 
            Results.Ok(new
            {
                success = true,
                grid = await service.GetDiscordServerGridAsync(id)
            }))
            .AllowAnonymous();

        group.MapPatch("/{id:int}/grid", async (
            int id,
            UpdateDiscordServerGridRequest request,
            IDiscordServerService service,
            ClaimsPrincipal user) => 
            Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_UPDATED,
                grid = await service.UpdateDiscordServerGridAsync(id, request, user)
            }))
            .RequireAuthorization();
    }
}