using System.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.DiscordServer;
using CrewlyAPI.Modules.Users.Requests;
using CrewlyAPI.Shared.Mappers.Responses.User;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using CrewlyAPI.Shared.Services.File;
using static CrewlyAPI.Shared.Mappers.ResponseMapper;
using CrewlyAPI.Modules.Auth;
using CrewlyAPI.Modules.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.Redis;

namespace CrewlyAPI.Modules.Users;

public class UserService : IUserService
{
    #region Fields & Constructor

    private readonly AppDbContext _db;
    private readonly IDiscordServerService _dcServerService;
    private readonly IFileService _fileService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public UserService(AppDbContext db, IDiscordServerService dcServerService, IFileService fileService)
    {
        _db = db;
        _dcServerService = dcServerService;
        _fileService = fileService;
    }

    #endregion

    #region User Profile & Queries (Getters)

    public async Task<object> GetUserDetailedAsync(string username)
    {
        var user = await _db.Users
            .AsNoTracking()
            .AsSplitQuery()
            .Include(u => u.UserAwards).ThenInclude(ua => ua.Award)
            .Include(u => u.Posts).ThenInclude(p => p.Game)
            .Include(u => u.Posts).ThenInclude(p => p.DiscordServer)
            .Include(u => u.Posts).ThenInclude(p => p.PostLikes)
            .Include(u => u.Posts).ThenInclude(p => p.PostComments).ThenInclude(c => c.User)
            .Include(u => u.UserFavouriteGames).ThenInclude(g => g.Game)
            .Include(u => u.Gameservers)
            .Include(u => u.DcServer).ThenInclude(s => s.Category)
            .Include(u => u.DcServer).ThenInclude(s => s.DcServerGrid)
            .Include(u => u.DcServer).ThenInclude(s => s.DcServerBadges).ThenInclude(b => b.Badge)
            .Include(u => u.DcServer).ThenInclude(s => s.DcServerRatings)
            .Include(u => u.DcServer).ThenInclude(s => s.DcServerRatings).ThenInclude(r => r.User) 
            .Include(u => u.DcServer).ThenInclude(s => s.DcServerThemes)
            .FirstOrDefaultAsync(u => u.Username == username);

        return (await user.MapToDetailedResponseAsync(_fileService, _dcServerService))!;
    }

    public async Task<List<UserNotificationResponse?>> GetUserNotificationsAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        
        var user = await _db.Users
            .Include(u => u.UserNotifications)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        var resNotifications = new List<UserNotificationResponse?>();

        foreach (var n in user.UserNotifications)
        {
            if (!n.Viewed) n.Viewed = true;
            resNotifications.Add(n.MapToResponse());
        }

        await _db.SaveChangesAsync();
        return resNotifications;
    }

    #endregion

    #region User Updates & Settings (Mutations)

    public async Task<string> UpdateAvatarAsync(IFormFile file, ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users.FindAsync(userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        var fileName = await _fileService.ReplaceFileAsync(file, "user/avatars", user.AvatarUrl);
        user.AvatarUrl = Path.GetFileName(fileName);

        await _db.SaveChangesAsync();

        return $"/user/avatars/{user.AvatarUrl}";
    }

    public async Task UpdateUserAsync(UpdateUserRequest dto, ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users.FindAsync(userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        if (!string.IsNullOrEmpty(dto.Username) && dto.Username != user.Username)
        {
            var isUsernameTaken = await _db.Users.AnyAsync(u => u.Username == dto.Username);
            if (isUsernameTaken)
                throw new DuplicateNameException(_messages.Error.USERNAME_TAKEN);
            
            _db.UsernameChanges.Add(new UsernameChange
            {
                UserId = user.Id,
                FromName = user.Username,
                ToName = dto.Username
            });
            user.Username = dto.Username;
        }

        user.Discord = dto.Discord ?? "";

        await _db.SaveChangesAsync();
    }

    public async Task<List<object>> UpdateUserVisualAsync(UpdateUserVisualRequest dto, ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users
            .Include(u => u.UserFavouriteGames)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        if (dto.Description != null)
        {
            if (dto.Description.Length > 255)
                throw new ArgumentException(_messages.Error.DESCRIPTION_TOO_LONG_255);
            
            user.Description = dto.Description;
        }

        var favouriteGames = new List<object>();

        if (dto.Games != null)
        {
            if (dto.Games.Count > 3)
                throw new ArgumentException(_messages.Error.MAXIMUM_3_FAVOURITE_GAME);

            _db.UserFavouriteGames.RemoveRange(user.UserFavouriteGames);

            var existingGames = await _db.Games
                .Where(g => dto.Games.Contains(g.Id))
                .ToListAsync();

            foreach (var game in existingGames)
            {
                _db.UserFavouriteGames.Add(new UserFavouriteGame
                {
                    UserId = user.Id,
                    GameId = game.Id
                });
                
                favouriteGames.Add(new { gameId = game.Id, game.Name });
            }
        }

        await _db.SaveChangesAsync();
        return favouriteGames;
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest dto, ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users.FindAsync(userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var isValid = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password);
        if (!isValid)
            throw new BadHttpRequestException(_messages.Error.INVALID_PASSWORD, StatusCodes.Status403Forbidden);

        user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateNotificationSettingsAsync(UserNotificationSettingsDto dto, ClaimsPrincipal user)
    {
        var userId = GetUserId(user);

        var settings = await _db.UserNotificationSettings
            .FirstOrDefaultAsync(s => s.UserId == userId);
        
        if (settings == null)
        {
            settings = new UserNotificationSetting
            {
                UserId = userId
            };

            _db.UserNotificationSettings.Add(settings);
            await _db.SaveChangesAsync();
        }

        settings.EnablePushNotifications = dto.EnablePushNotifications;
        settings.EnableEmailNotifications = dto.EnableEmailNotifications;
        settings.EnableCommentNotifications = dto.EnableCommentNotifications;
        settings.EnableLikeNotifications = dto.EnableLikeNotifications;
        settings.EnableSystemNotifications = dto.EnableSystemNotifications;
        settings.EnableWeeklyStatNotifications = dto.EnableWeeklyStatNotifications;
        settings.EnableAdInteractions = dto.EnableAdInteractions;

        await _db.SaveChangesAsync();
    }

    #endregion

    #region Awards & Invites

    public async Task<List<object>> CheckAndGiveAwardsAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users
            .Include(u => u.UserAwards)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var ownedAwardIds = user.UserAwards
            .Select(ua => ua.AwardId)
            .ToList();

        var unownedAwards = await _db.Awards
            .Where(a => !ownedAwardIds.Contains(a.Id))
            .ToListAsync();

        var newAwards = new List<object>();

        foreach (var award in unownedAwards)
        {
            var isCompleted = await CheckAwardRequirementAsync(user.Id, award.Id);
            if (!isCompleted) continue;

            _db.UserAwards.Add(new UserAward
            {
                UserId = user.Id,
                AwardId = award.Id,
                Date = DateTime.UtcNow
            });

            newAwards.Add(new
            {
                award.Id,
                award.Name,
                Description = award.Description.Replace("[Felhasználónév]", user.Username),
                award.Subdescription,
                award.Image
            });
        }

        if (newAwards.Count > 0)
            await _db.SaveChangesAsync();

        return newAwards;
    }
    
    public async Task<(object level, int inviteCount)> GetUserInvitesAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var user = await _db.Users.FindAsync(userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var inviteCount = await _db.Users.CountAsync(u => u.Referral == user.Username);
        var level = await HandleInviteLevelsAsync(user.Id, inviteCount);

        return (level, inviteCount);
    }

    #endregion

    #region External Servers (Discord & Game Servers)

    public async Task<List<object>> GetUserGameServerAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);

        var user = await _db.Users
            .AsSplitQuery()
            .Include(u => u.Gameservers)
            .Include(u => u.GameserverAdministrators)
                .ThenInclude(a => a.GameServer)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var sevenDaysAgoUtc = DateTime.UtcNow.AddDays(-7);

        var last7DaysStrings = Enumerable.Range(0, 7)
            .Select(i => DateTime.UtcNow.AddDays(-i).ToString("yyyy-MM-dd"))
            .ToArray();

        var gameServers = new List<object>();

        async Task<(int blupsLast7Days, int viewLast7Days)> GetStatsAsync(int gameServerId)
        {
            var blups = await _db.GameserverBlupGivens
                .CountAsync(b => b.GameServerId == gameServerId && b.Date >= sevenDaysAgoUtc);
            
            var minDateString = DateTime.UtcNow.AddDays(-6).ToString("yyyy-MM-dd");
            
            var views = await _db.GameserverAnalytics
                .Where(a => a.GameServerId == gameServerId && string.Compare(a.Date, minDateString) >= 0)
                .SumAsync(a => (int?)a.Views) ?? 0;
            
            return (blups, views);
        }
        
        var allServerIds = user.Gameservers.Select(g => g.Id)
            .Concat(user.GameserverAdministrators?.Where(a => a.GameServer != null).Select(a => a.GameServer.Id) ?? [])
            .Distinct()
            .ToList();

        var activeStylesQuery = await _db.UserPurchasedItems
            .AsNoTracking()
            .Include(pi => pi.ShopItem)
            .Include(pi => pi.Category)
            .Where(pi => pi.IsActive == true
                         && EF.Functions.Like(pi.Category.Category, "gs%")
                         && allServerIds.Contains(pi.TargetId))
            .ToListAsync();

        var activeStyles = activeStylesQuery
            .GroupBy(pi => pi.TargetId)
            .ToDictionary(g => g.Key, g => g.Select(pi => new ActiveStyleResponse
            {
                ItemKey = pi.ShopItem?.ItemKey ?? string.Empty,
                Type = pi.ShopItem?.Type ?? string.Empty,
                Category = pi.ShopItem?.Category?.Category ?? string.Empty,
                Name = pi.ShopItem?.Name ?? string.Empty,
                Description = pi.ShopItem?.Description ?? string.Empty,
                CustomData = pi.CustomData
            }).ToList());
        
        foreach (var g in user.Gameservers)
        {
            var (blups, views) = await GetStatsAsync(g.Id);

            var posts = await PostService.FetchPostsAsync(_db.Posts, serverId: g.Id)
                .ToListAsync();
            
            var news = posts
                .Select(p => p.MapToDetailedResponse(_fileService, userId))
                .Where(p => p != null)
                .ToList();

            gameServers.Add(new
            {
                g.Id,
                g.UserId,
                g.GameId,
                g.Name,
                g.Motto,
                g.Description,
                g.Ip,
                g.DiscordServerId,
                g.DiscordInvite,
                g.Logo,
                g.Banner,
                IsAdministrator = false,
                AccessLevel = (int?)null,
                Stats = new
                {
                    BlupsLast7Days = blups,
                    ViewsLast7Days = views
                },
                News = news,
                Styles = activeStyles.GetValueOrDefault(g.Id, [])
            });
        }
        
        if (user.GameserverAdministrators != null)
        {
            foreach (var a in user.GameserverAdministrators.Where(x => x.GameServer != null))
            {
                if (gameServers.Any(s => ((dynamic)s).Id == a.GameServer.Id))
                    continue;
                
                var (blups, views) = await GetStatsAsync(a.GameServer.Id);

                var posts = await PostService.FetchPostsAsync(_db.Posts, serverId: a.GameServer.Id)
                    .ToListAsync();

                var news = posts
                    .Select(p => p.MapToDetailedResponse(_fileService, userId))
                    .Where(p => p != null)
                    .ToList();

                gameServers.Add(new
                {
                    a.GameServer.Id,
                    a.GameServer.UserId,
                    a.GameServer.GameId,
                    a.GameServer.Name,
                    a.GameServer.Motto,
                    a.GameServer.Description,
                    a.GameServer.Ip,
                    a.GameServer.DiscordServerId,
                    a.GameServer.DiscordInvite,
                    a.GameServer.Logo,
                    a.GameServer.Banner,
                    IsAdministrator = true,
                    AccessLevel = a.AccessLevel,
                    Stats = new
                    {
                        BlupsLast7Days = blups,
                        ViewsLast7Days = views
                    },
                    News = news,
                    Styles = activeStyles.GetValueOrDefault(a.GameServer.Id, [])
                });
            }
        }

        if (gameServers.Count == 0)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        return gameServers;
    }

    public async Task<object> GetUserDiscordServerAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);

        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.DcServer)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        if (user.DcServer is null)
            return false;

        var discordData = await _dcServerService.GetDiscordServerDataAsync(user.DcServer.DiscordInvite);

        return new
            {
                user.DcServer.Id, user.DcServer.DiscordInvite,
                DiscordGuildName = discordData.GuildName,
                DiscordGuildIcon = discordData.GuildIcon,
                user.DcServer.Description, user.DcServer.CategoryId,
                user.DcServer.BannerUrl, user.DcServer.Highlighted, user.DcServer.Verified,
                user.DcServer.Disabled, user.DcServer.Date, onlineCount = discordData.OnlineCount,
                memberCount = discordData.MemberCount
            };
    }

    #endregion

    #region Private Helper Methods
    
    private static int GetUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                      ?? user.FindFirst("sub")?.Value;

        return int.Parse(idClaim!);
    }

    private async Task<object> HandleInviteLevelsAsync(int userId, int inviteCount)
    {
        var levels = await _db.InviteLevels.OrderBy(l => l.Threshold).ToListAsync();
        var achievedLevelIds = await _db.UserInviteLevels
            .Where(l => l.UserId == userId)
            .Select(l => l.Level)
            .ToListAsync();

        var newLevel = false;
        
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        foreach (var level in levels)
        {
            if (inviteCount < level.Threshold || achievedLevelIds.Contains(level.Level)) continue;
            _db.UserInviteLevels.Add(new UserInviteLevel
            {
                UserId = userId,
                Level = level.Level,
                AnimationShown = false
            });
            
            user?.Blups += level.Reward;

            newLevel = true;
        }

        if (newLevel)
            await _db.SaveChangesAsync();

        var pendingAnimation = await _db.UserInviteLevels
            .Where(l => l.UserId == userId && l.AnimationShown == false)
            .OrderByDescending(l => l.Level)
            .Select(l => (int?)l.Level)
            .FirstOrDefaultAsync();

        var maxLevel = await _db.UserInviteLevels
            .Where(l => l.UserId == userId)
            .MaxAsync(l => (int?)l.Level) ?? 0;

        return new
        {
            currentLevel = maxLevel,
            newLevel,
            showAnimationFor = (object?)pendingAnimation ?? false
        };
    }
    
    private async Task<bool> CheckAwardRequirementAsync(int userId, int awardId)
    {
        return awardId switch
        {
            1 => await _db.Users.AnyAsync(u => u.Id == userId && u.RegDate <= DateTime.UtcNow.AddYears(-1)),
            2 => await _db.Users.AnyAsync(u => u.Id == userId && u.RegDate <= DateTime.UtcNow.AddYears(-2)),
            3 => await _db.Users.AnyAsync(u => u.Id == userId
                                               && u.AvatarUrl != "DefaultProfilePicture.png"
                                               && u.Description != null && u.Description != ""
                                               && u.Discord != ""),
            4 => await _db.PostComments.CountAsync(c => c.UserId == userId) >= 5,
            5 => await _db.Posts.AnyAsync(p => p.UserId == userId),
            12 => await _db.Posts.CountAsync(p => p.UserId == userId) >= 5,
            13 => await _db.Posts.AnyAsync(p => p.UserId == userId
                                                && p.Date >= new DateTime(2024, 7, 24, 0, 0, 0, DateTimeKind.Utc)
                                                && p.Date <= new DateTime(2024, 8, 2, 23, 59, 59, DateTimeKind.Utc)),
            _ => false
        };
    }

    #endregion
}