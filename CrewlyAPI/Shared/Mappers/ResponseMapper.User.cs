using CrewlyAPI.Models;
using CrewlyAPI.Modules.Auth;
using CrewlyAPI.Modules.DiscordServer;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.User;
using CrewlyAPI.Shared.Services.File;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static UserResponse? MapToResponse(this User? u, IFileService fileService, UserNotificationSettingsDto? notificationSetting = null)
    {
        if (u is null) return null;

        return new UserResponse
        {
            Id = u.Id,
            Username = u.Username,
            AvatarUrl = ResolveImagePath(fileService, "/user/avatars", u.AvatarUrl),
            Moderator = u.Moderator,
            Email = u.Email,
            Blups = u.Blups,
            NotificationSettings = notificationSetting!
        };
    }

    public static UserCompactResponse? MapToCompactResponse(this User? u, IFileService fileService)
    {
        if (u is null) return null;

        return new UserCompactResponse
        {
            Id = u.Id,
            Username = u.Username,
            AvatarUrl = ResolveImagePath(fileService, "/user/avatars", u.AvatarUrl)
        };
    }

    public static async Task<UserDetailResponse?> MapToDetailedResponseAsync(this User? u, IFileService fileService, IDiscordServerService discordServerService)
    {
        if (u is null) return null;
        var dcServerData = new DcServerDataResponse();
        if (u.DcServer != null)
            dcServerData = await discordServerService.GetDiscordServerDataAsync(u.DcServer.DiscordInvite);

        return new UserDetailResponse
        {
            Id = u.Id,
            Username = u.Username,
            Discord = u.Discord,
            AvatarUrl = ResolveImagePath(fileService, "/user/avatars", u.AvatarUrl),
            Description = u.Description ?? string.Empty,
            Moderator = u.Moderator,
            Awards = u.UserAwards?.Select(ua => ua.Award.MapToResponse(fileService)).Where(a => a != null).Cast<UserAwardResponse>().ToList() ?? [],
            FavouriteGames = u.UserFavouriteGames?.Select(g => g.MapToResponse()).Where(g => g != null).Cast<UserFavouriteGameResponse>().ToList() ?? [],
            GameServer = u.Gameservers?.Select(gs => gs.MapToResponse(fileService)).Where(gs => gs != null).Cast<PostServerResponse>().ToList() ?? [],
            DiscordServer = u.DcServer?.MapToDetailedResponse(fileService, dcServerData, includeStyles: false)
        };
    }
    
    public static UserAwardResponse? MapToResponse(this Award? a, IFileService fileService)
    {
        if (a is null) return null;
        
        return new UserAwardResponse
        {
            Id = a.Id,
            Name = a.Name,
            Image = fileService.GetValidFilePath($"/user/badges/{a.Image}")
        };
    }
    
    public static UserFavouriteGameResponse? MapToResponse(this UserFavouriteGame? g)
    {
        return g is null ? null : new UserFavouriteGameResponse { Id = g.GameId, Name = g.Game?.Name ?? string.Empty };
    }
    
    public static UserNotificationResponse? MapToResponse(this UserNotification? n)
    {
        if (n is null) return null;
        
        return new UserNotificationResponse
        {
            Id = n.Id, UserId = n.UserId, Type = n.Type, Title = n.Title, Reason = n.Reason,
            Message = n.Message, AdminId = n.AdminId, Distributed = n.Distributed,
            Status = n.Status, Viewed = n.Viewed, Date = n.Date
        };
    }
}