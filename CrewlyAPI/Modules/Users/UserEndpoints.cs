using System.Security.Claims;
using CrewlyAPI.Modules.Auth;
using CrewlyAPI.Modules.Users.Requests;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Users;

public static class UserEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/user").WithTags("User");

        group.MapGet("/{username}", async (string username, IUserService service) 
            => Results.Ok(new { success = true, user = await service.GetUserDetailedAsync(username) }))
            .AllowAnonymous();

        group.MapGet("/notifications", async (ClaimsPrincipal user, IUserService service)
            => Results.Ok(new { success = true, notifications = await service.GetUserNotificationsAsync(user) }))
            .RequireAuthorization();

        group.MapPost("/uploadAvatar", async (IFormFile file, ClaimsPrincipal user, IUserService service) =>
        {
            var webpPath = await service.UpdateAvatarAsync(file, user);
            return Results.Ok(new { success = true, webpPath, message = Messages.Info.SUCCESSFULLY_UPDATED });
        })
        .RequireAuthorization()
        .DisableAntiforgery();

        group.MapPatch("/edit", async (UpdateUserRequest request, ClaimsPrincipal user, IUserService service) =>
        {
            await service.UpdateUserAsync(request, user);
            return Results.Ok(new { success = true, message = Messages.Info.SUCCESSFULLY_UPDATED });
        })
        .RequireAuthorization();

        group.MapPatch("/editVisual", async (UpdateUserVisualRequest request, ClaimsPrincipal user, IUserService service) =>
        {
            var favouriteGames = await service.UpdateUserVisualAsync(request, user);
            return Results.Ok(new { success = true, message = Messages.Info.SUCCESSFULLY_UPDATED, favouriteGames });
        })
        .RequireAuthorization();

        group.MapPost("/changePassword", async (ChangePasswordRequest request, ClaimsPrincipal user, IUserService service) =>
        {
            await service.ChangePasswordAsync(request, user);
            return Results.Ok(new { success = true, message = Messages.Info.SUCCESSFULLY_UPDATED });
        })
        .RequireAuthorization();

        group.MapPut("/settings/notification", async (
            UserNotificationSettingsDto dto,
            IUserService service,
            ClaimsPrincipal user) =>
        {
            await service.UpdateNotificationSettingsAsync(dto, user);
            return Results.Ok(new { success = true, message = Messages.Info.SUCCESSFULLY_UPDATED });
        })
        .RequireAuthorization();

        group.MapGet("/stats", async (ClaimsPrincipal user, IUserService service)
            => Results.Ok(new { success = true, newAwards = await service.CheckAndGiveAwardsAsync(user) }))
            .RequireAuthorization();

        group.MapGet("/gameServer", async (ClaimsPrincipal user, IUserService service) =>
        {
            var gameServers = await service.GetUserGameServerAsync(user);
            return Results.Ok(new { success = true, gameservers = gameServers });
        })
        .RequireAuthorization();

        group.MapGet("/discordServer", async (ClaimsPrincipal user, IUserService service)
            => Results.Ok(new { success = true, discordServer = await service.GetUserDiscordServerAsync(user) }))
            .RequireAuthorization();

        group.MapGet("/invites", async (ClaimsPrincipal user, IUserService service) =>
        {
            var (level, inviteCount) = await service.GetUserInvitesAsync(user);
            return Results.Ok(new { success = true, invites = inviteCount, level });
        })
        .RequireAuthorization();
    }
}