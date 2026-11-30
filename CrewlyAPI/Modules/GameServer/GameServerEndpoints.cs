using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Modules.GameServer.Requests;
using CrewlyAPI.Modules.GameServer.Requests.Admin;
using CrewlyAPI.Shared.Services.Blup;
using CrewlyAPI.Shared.Services.Blup.Requests;
using CrewlyAPI.Shared.Services.File.Requests;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer;

public static class GameServerEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapGameServerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("gameServer").WithTags("GameServer");

        // ================================= [GAME SERVER ENDPOINTS] ================================= //

        group.MapGet("/", async ([AsParameters] GetGameServersRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                gameServers = await service.GetGameServersAsync(dto.Page, user)
            }))
            .AllowAnonymous();
        
        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                gameServer = await service.GetGameServerByIdAsync(id, user)
            }))
            .AllowAnonymous();
        
        group.MapPost("/", async ([FromForm] CreateGameServerRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                gameServer = await service.CreateGameServerAsync(dto, user)
            }))
            .DisableAntiforgery()
            .RequireAuthorization();
        
        group.MapPatch("/{id:int}", async (int id, UpdateGameServerRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                updatedGameServer = await service.UpdateGameServerAsync(id, dto, user)
            }))
            .RequireAuthorization();
        
        group.MapPatch("/{id:int}/updateBanner", async (int id, [FromForm] UploadFileRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                path = await service.UploadGameServerBannerAsync(id, dto.file!, user)
            }))
            .RequireAuthorization()
            .DisableAntiforgery();
        
        group.MapPatch("/{id:int}/updateLogo", async (int id, [FromForm] UploadFileRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                path = await service.UploadGameServerLogoAsync(id, dto.file!, user)
            }))
            .RequireAuthorization()
            .DisableAntiforgery();
        
        group.MapDelete("/{id:int}", async (int id, ClaimsPrincipal user, IGameServerService service) =>
            {
                await service.DeleteGameServerByIdAsync(id, user);

                return Results.NoContent();
            })
            .RequireAuthorization();
    
        // ================================= [GAME SERVER ENDPOINTS] ================================= //

        // ================================= [GAME BLUP/RATE ENDPOINTS] ================================= //

        group.MapPost("/{id:int}/giveBlup", async (int id, GiveBlupRequest dto, HttpContext context, IBlupService service) =>
            await service.GiveBlupToGameServerAsync(id, dto, context.Request.Headers.Authorization.ToString()))
            .RequireAuthorization();
        
        group.MapPost("/{id:int}/rate",
                async (int id, RateGameServerRequest dto, ClaimsPrincipal user, IGameServerService service) =>
                {
                    await service.RateAsync(id, dto, user);

                    return Results.Ok(new
                    {
                        success = true
                    });
                })
            .RequireAuthorization();
        
        group.MapGet("/rating/{rateId:int}/like", async ([Required] int rateId, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                liked = await service.ToggleRatingLikeAsync(rateId, user)
            }));
        
        group.MapDelete("/{id:int}/rate", async (int id, ClaimsPrincipal user, IGameServerService service) =>
            {
                await service.DeleteRatingAsync(id, user);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.SUCCESSFULLY_DELETED
                });
            })
            .RequireAuthorization();
        
        // ================================= [GAME BLUP/RATE ENDPOINTS] ================================= //

        // ================================= [GAME SERVER BUTTON ENDPOINTS] ================================= //

        group.MapPost("/{id:int}/button",
                async (int id, GameServerButtonRequest dto, ClaimsPrincipal user, IGameServerService service) =>
                {
                    dynamic result = await service.AddButtonAsync(id, dto, user);

                    return Results.Ok(new
                    {
                        success = true,
                        result.button,
                        result.totalCount,
                        result.maxSlots
                    });
                })
            .RequireAuthorization();

        group.MapDelete("/{id:int}/button/{buttonId:int}",
                async (int id, int buttonId, ClaimsPrincipal user, IGameServerService service) =>
                {
                    await service.DeleteButtonAsync(id, buttonId, user);
                    return Results.NoContent();
                })
            .RequireAuthorization();

        // ================================= [GAME SERVER BUTTON ENDPOINTS] ================================= //
        
        // ================================= [GAME SERVER COMMENT ENDPOINTS] ================================= //
        /*
        group.MapPost("/{id:int}/comment", async (int id, GameServerCommentRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            await service.CreateCommentAsync(id, user!, dto))
            .RequireAuthorization();
        
        group.MapPost("/{id:int}/comment/{commentId:int}/like", async (int id, int commentId, ClaimsPrincipal user, IGameServerService service) =>
            await service.LikeCommentAsync(id, commentId, user!))
            .RequireAuthorization();
        
        group.MapPatch("/{id:int}/comment/{commentId:int}", async (int id, int commentId, GameServerCommentRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            await service.UpdateCommentAsync(id, commentId, dto, user!))
            .RequireAuthorization();
        
        group.MapDelete("/{id:int}/comment/{commentId:int}", async (int id, int commentId, ClaimsPrincipal user, IGameServerService service) =>
            await service.DeleteCommentAsync(id, commentId, user!))
            .RequireAuthorization();
        */
        // ================================= [GAME SERVER COMMENT ENDPOINTS] ================================= //

        // ================================= [GAME SERVER ADMIN ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/admin", async (int id, ClaimsPrincipal user, IGameServerService service) =>
            {
                var result = await service.GetAdminsAsync(id, user);

                return Results.Ok(new
                {
                    success = true,
                    admins = result
                });
            })
            .RequireAuthorization();

        group.MapPost("/{id:int}/admin", async (int id, AddGameServerAdminRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                newAdmin = await service.AddAdminAsync(id, dto, user)
            }))
            .RequireAuthorization();
        
        group.MapDelete("/{id:int}/admin/{adminId:int}",
                async (int id, int adminId, ClaimsPrincipal user, IGameServerService service) =>
                {
                    await service.DeleteAdminAsync(id, adminId, user);

                    return Results.NoContent();
                })
            .RequireAuthorization();

        // ================================= [GAME SERVER ADMIN ENDPOINTS] ================================= //

        // ================================= [GAME SERVER ANALYTICS ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/analytics", async (int id, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                statistics = await service.GetAnalyticsAsync(id)
            }))
            .AllowAnonymous();

        // ================================= [GAME SERVER ANALYTICS ENDPOINTS] ================================= //

        // ================================= [GAME SERVER DISCORD ENDPOINTS] ================================= //

        group.MapPost("/{id:int}/connectDiscord", async (int id, ConnectDiscordRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            {
                await service.ConnectDiscordAsync(id, dto, user);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.DISCORD_CONNECTED
                });
            })
            .RequireAuthorization();

        // ================================= [GAME SERVER DISCORD ENDPOINTS] ================================= //

        // ================================= [GAME SERVER GALLERY ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/gallery", async (int id, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                images = await service.GetGalleryAsync(id)
            }))
            .AllowAnonymous();

        group.MapPost("/{id:int}/gallery", async (int id, [FromForm] UploadFileRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_UPDATED,
                images = await service.UploadGalleryImageAsync(id, dto.file!, user)
            }))
            .RequireAuthorization()
            .DisableAntiforgery();
        
        group.MapPatch("/{id:int}/gallery", async (int id, UpdateGameServerGalleryOrderRequest dto, ClaimsPrincipal user, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                image = await service.UpdateGalleryOrderAsync(id, dto, user)
            }))
            .RequireAuthorization();

        group.MapDelete("/{id:int}/gallery/{imageId:int}",
                async (int id, int imageId, ClaimsPrincipal user, IGameServerService service) =>
                {
                    await service.DeleteGalleryImageAsync(id, imageId, user);

                    return Results.Ok();
                })
            .RequireAuthorization();

        // ================================= [GAME SERVER GALLERY ENDPOINTS] ================================= //

        // ================================= [GAME SERVER GRID ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/grid", async (int id, IGameServerService service) =>
            Results.Ok(new
            {
                success = true,
                grid = await service.GetGridAsync(id)
            }))
            .AllowAnonymous();

        group.MapPatch("/{id:int}/grid",
                async (int id, UpdateGameServerGridRequest dto, ClaimsPrincipal user, IGameServerService service) =>
                {
                    await service.UpdateGridAsync(id, dto, user);

                    return Results.Ok(new
                    {
                        success = true,
                        message = Messages.Info.SUCCESSFULLY_UPDATED
                    });
                })
            .RequireAuthorization();

        // ================================= [GAME SERVER GRID ENDPOINTS] ================================= //

        // ================================= [GAME SERVER BADGE ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/badges", async (int id, ClaimsPrincipal user, IGameServerService service) =>
            {
                dynamic result = await service.GetGameServerBadgesAsync(id, user);

                return Results.Ok(new
                {
                    success = true,
                    result.badges,
                    result.maxSlots
                });
            })
            .RequireAuthorization();

        group.MapPatch("/{id:int}/badges", async (int id, UpdateGameServerBadgesRequest dto, ClaimsPrincipal user, IGameServerService service) =>
                Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.SUCCESSFULLY_UPDATED,
                    badges = await service.UpdateGameServerBadgesAsync(id, dto, user)
                }))
            .RequireAuthorization();

        // ================================= [GAME SERVER BADGE ENDPOINTS] ================================= //

        // ================================= [GAME SERVER STYLES ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/styles", async (int id, ClaimsPrincipal user, IGameServerService service) => 
            Results.Ok(new
            {
                success = true,
                styles = await service.GetGameServerStylesAsync(id, user)
            }))
            .RequireAuthorization();

        group.MapPost("/{id:int}/styles/{purchaseId:int}/toggle",
                async (int id, int purchaseId, ClaimsPrincipal user, IGameServerService service) =>
                    Results.Ok(new
                    {
                        success = true,
                        isActive = await service.ToggleGameServerStyleAsync(id, purchaseId, user)
                    }))
            .RequireAuthorization();
        
        // ================================= [GAME SERVER STYLES ENDPOINTS] ================================= //
    }
}