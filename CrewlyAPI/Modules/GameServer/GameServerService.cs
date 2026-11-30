using System.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.GameServer.Requests;
using CrewlyAPI.Modules.GameServer.Requests.Admin;
using CrewlyAPI.Modules.Post;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Gameserver;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.GameStatistics;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using CrewlyAPI.Modules.DiscordServer;

namespace CrewlyAPI.Modules.GameServer;

public class GameServerService : IGameServerService
{
    #region Fields & Constructor

    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();
    private readonly IFileService _fileService;
    private readonly GameStatisticsService _gameStatisticService;
    private readonly INotificationInternalService _notificationInternal;
    private readonly IDistributedCache _cache;
    private readonly IDiscordServerService _dcServerService;

    public GameServerService(AppDbContext db, TokenService tokenService, IFileService fileService, GameStatisticsService gameStatisticsService, INotificationInternalService notificationInternal, IDistributedCache cache, IDiscordServerService dcServerService)
    {
        _db = db;
        _tokenService = tokenService;
        _fileService = fileService;
        _gameStatisticService = gameStatisticsService;
        _notificationInternal = notificationInternal;
        _cache = cache;
        _dcServerService = dcServerService;
    }

    #endregion

    #region Server CRUD & Retrieval

    public async Task<List<GameServerResponse>> GetGameServersAsync(int page, ClaimsPrincipal? user)
    {
        var userId = user != null ? GetUserId(user) : null;
        User? userDb = null;
        if (userId != null)
        {
            userDb = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (userDb is null)
                throw new UnauthorizedAccessException();
        }

        var gameServers = await FetchGameServersAsync(_db.Gameservers, page, 5);
        if (gameServers.Count <= 0)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var statsTasks = gameServers.Select(async s => new
        {
            ServerId = s.Id,
            Stats = await GetCachedGameStatsAsync(s.Game.Name, s.Ip)
        });

        var statsResults = await Task.WhenAll(statsTasks);
        var statsDict = statsResults.ToDictionary(x => x.ServerId, x => x.Stats);

        var topRankByServerId = await GetTopRatedServerRanksAsync();

        var serverIds = gameServers.Select(s => s.Id).ToList();
        
        var dcServerIds = gameServers
            .Where(s => s.DiscordServerId.HasValue)
            .Select(s => s.DiscordServerId!.Value)
            .Distinct()
            .ToList();

        var dcServersDict = await _db.DcServers
            .Include(d => d.DcServerRatings)
            .Include(d => d.DcServerBadges)
                .ThenInclude(b => b.Badge)
            .Include(d => d.DcServerComments)
            .Where(d => dcServerIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id);

        var activeStylesQuery = await _db.UserPurchasedItems
            .AsNoTracking()
            .Include(pi => pi.ShopItem)
            .Include(pi => pi.Category)
            .Where(pi => pi.IsActive == true
                && EF.Functions.Like(pi.Category.Category, "gs%")
                && serverIds.Contains(pi.TargetId))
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
        List<GameServerResponse?> responses = [];

        var newsQuery = PostService.FetchPostsAsync(_db.Posts)
            .Where(p => p.ServerId != null && serverIds.Contains(p.ServerId.Value));

        var allNews = await newsQuery.ToListAsync();

        foreach (var newsItem in allNews)
        {
            newsItem.Views++;
        }

        if (allNews.Count > 0)
        {
            await _db.SaveChangesAsync();
        }

        var newsByServerId = allNews
            .GroupBy(p => p.ServerId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var badgeAwards = await _db.GameserverBadgeAwards
            .Include(a => a.Badge)
            .Where(a => serverIds.Contains(a.GameServerId))
            .ToListAsync();
 
        var badgesByServerId = badgeAwards
            .Where(a => a.IsActive)
            .GroupBy(a => a.GameServerId)
            .ToDictionary(
                g => g.Key,
                g => {
                    var server = gameServers.FirstOrDefault(s => s.Id == g.Key);
                    var maxSlots = BaseBadgeSlots + (server?.PurchasedBadgeSlots ?? 0);

                    return g.OrderBy(a => a.Position)
                            .Take(maxSlots)
                            .Select(a => a.MapToResponse(_fileService))
                            .Where(b => b != null)
                            .Cast<GameServerBadgeResponse>()
                            .ToList();
                });
        
        foreach (var s in gameServers)
        {
            var statistics = statsDict.GetValueOrDefault(s.Id) ?? GameStatisticsResult.Fail();
            
            topRankByServerId.TryGetValue(s.Id, out var topRank);

            var news = newsByServerId.GetValueOrDefault(s.Id, []);
            var badges = badgesByServerId.GetValueOrDefault(s.Id, []);

            DcServer? dcServer = s.DiscordServerId.HasValue 
                ? dcServersDict.GetValueOrDefault(s.DiscordServerId.Value) 
                : null;

            responses.Add(s.MapToDetailedResponse(
                _fileService,
                userDb,
                dcServer,
                null,
                statistics,
                activeStyles.GetValueOrDefault(s.Id, []),
                news,
                badges,
                topRank > 0 ? topRank : null));
        }

        return responses!;
    }

    public async Task<GameServerResponse> GetGameServerByIdAsync(int id, ClaimsPrincipal? user)
    {
        var userId = user != null ? GetUserId(user) : null;
        User? userDb = null;
        if (userId != null)
        {
            userDb = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (userDb is null)
                throw new UnauthorizedAccessException();
        }

        var gameServer = await _db.Gameservers
            .Include(g => g.Game)
            .Include(g => g.User)
            .Include(g => g.GameserverButtons)
            .Include(g => g.GameserverRatings)
            .ThenInclude(r => r.User)
            .Include(g => g.GameserverRatings)
            .ThenInclude(r => r.Likes)
            .ThenInclude(r => r.User)
            .Include(g => g.GameserverComments)
            .ThenInclude(c => c.User)
            .Include(g => g.GameserverComments)
            .ThenInclude(c => c.GameserverCommentLikes)
            .Include(g => g.GameserverGalleryImages)
            .Include(g => g.GameserverBadgeAwards)
            .ThenInclude(a => a.Badge)
            .FirstOrDefaultAsync(g => g.Id == id);
        
        if (gameServer == null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var grid = await EnsureGridAsync(gameServer);
        
        var statistics = await GetCachedGameStatsAsync(gameServer.Game.Name, gameServer.Ip);

        var topRankByServerId = await GetTopRatedServerRanksAsync();
        topRankByServerId.TryGetValue(gameServer.Id, out var topRank);

        var todayUtcStr = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var analytics = await _db.GameserverAnalytics
            .FirstOrDefaultAsync(a => a.GameServerId == gameServer.Id && a.Date == todayUtcStr);
        
        if (analytics == null)
        {
            _db.GameserverAnalytics.Add(new GameserverAnalytic
            {
                GameServerId = gameServer.Id,
                Date = todayUtcStr,
                Views = 1
            });
        }
        else
        {
            analytics.Views += 1;
        }

        var news = await PostService.FetchPostsAsync(_db.Posts, serverId: gameServer.Id).ToListAsync();

        if (news.Count > 0)
        {
            foreach (var newsItem in news)
            {
                newsItem.Views++;
            }

            await _db.SaveChangesAsync();
        }

        var maxBadgeSlots = BaseBadgeSlots + gameServer.PurchasedBadgeSlots;

        var badges = gameServer.GameserverBadgeAwards
            .Where(a => a.IsActive)
            .OrderBy(a => a.Position)
            .Take(maxBadgeSlots)
            .Select(a => a.MapToResponse(_fileService))
            .Where(b => b != null)
            .Cast<GameServerBadgeResponse>()
            .ToList();

        var activeStyles = await _db.UserPurchasedItems
            .AsNoTracking()
            .Include(pi => pi.ShopItem)
            .Include(pi => pi.Category)
            .Where(pi => pi.IsActive == true
                && EF.Functions.Like(pi.Category.Category, "gs%")
                && pi.TargetId == id)
            .Select(pi => new ActiveStyleResponse
            {
                ItemKey = pi.ShopItem.ItemKey,
                Type = pi.ShopItem.Type,
                Category = pi.ShopItem.Category != null ? pi.ShopItem.Category.Category : "",
                Name = pi.ShopItem.Name,
                Description = pi.ShopItem.Description ?? "",
                CustomData = pi.CustomData
            })
            .ToListAsync();
        
        DcServer? dcServer = null;
        DcServerDataResponse? discordData = null;
        if (gameServer.DiscordServerId != null)
        {
            dcServer = await _db.DcServers
                .Include(d => d.DcServerRatings)
                .Include(d => d.DcServerBadges)
                .ThenInclude(b => b.Badge)
                .Include(d => d.DcServerComments)
                .FirstOrDefaultAsync(d => d.Id == gameServer.DiscordServerId);

            if (dcServer != null)
                discordData = await _dcServerService.GetDiscordServerDataAsync(dcServer.DiscordInvite);
        }

        var response = gameServer.MapToDetailedResponse(
            _fileService,
            userDb,
            dcServer,
            discordData,
            statistics,
            activeStyles,
            news,
            badges,
            topRank > 0 ? topRank : null);

        return response!;
    }

    public async Task<PostServerResponse> CreateGameServerAsync(CreateGameServerRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var existsGameServer = await _db.Gameservers.AnyAsync(g => g.UserId == userId);
        if (existsGameServer)
            throw new DuplicateNameException(_messages.Error.YOU_ALREADY_HAVE_GAME_SERVER);

        var existsGame = await _db.Games.AnyAsync(g => g.Id == dto.GameId);
        if (!existsGame)
            throw new KeyNotFoundException(_messages.Error.GAME_NOT_FOUND);

        if (dto.DiscordServerId != null)
        {
            var existsDiscordServer = await _db.DcServers.AnyAsync(d => d.Id == dto.DiscordServerId);
            if (!existsDiscordServer)
                throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        }
        
        if (!string.IsNullOrWhiteSpace(dto.DiscordInvite) && !dto.DiscordInvite.Contains("discord.gg/"))
            throw new BadHttpRequestException(_messages.Error.INVALID_DISCORD_INVITE);

        var logoPath = dto.Logo != null
            ? Path.GetFileName(await _fileService.UploadFileAsync(dto.Logo, "game-server/logos"))
            : string.Empty;
        var bannerPath = dto.Banner != null
            ? Path.GetFileName(await _fileService.UploadFileAsync(dto.Banner, "game-server/banners"))
            : string.Empty;

        var newGrid = new GameserverGrid
        {
            ServerStatusPosition = 1,
            AboutServerPosition = 2,
            NewsPosition = 3,
            GalleryPosition = 4,
            SendBlupsPanelPosition = 5,
            LinksPosition = 6
        };

        _db.GameserverGrids.Add(newGrid);
        await _db.SaveChangesAsync();

        var newGameServer = new Gameserver
        {
            UserId = userId,
            GameId = dto.GameId ?? 0,
            Name = dto.Name,
            Motto = dto.Motto ?? null,
            Description = dto.Description,
            Ip = dto.Ip,
            DiscordServerId = dto.DiscordServerId ?? null,
            DiscordInvite = dto.DiscordInvite ?? null,
            Logo = logoPath,
            Banner = bannerPath,
            GridId = newGrid.Id
        };

        _db.Gameservers.Add(newGameServer);
        await _db.SaveChangesAsync();
        
        var newGameServerPost = new Models.Post
        {
            UserId = userId,
            Body = $"Megnyitott a {newGameServer.Name} szervere!",
            Type = "server",
            Date = DateTime.UtcNow,
            LastModified = DateTime.UtcNow,
            ServerId = newGameServer.Id
        };
        
        _db.Posts.Add(newGameServerPost);
        await _db.SaveChangesAsync();

        var gs = await _db.Gameservers.FirstOrDefaultAsync(g => g.UserId == newGameServer.UserId);

        return gs.MapToResponse(_fileService)!;
    }

    public async Task<PostServerResponse> UpdateGameServerAsync(int id, UpdateGameServerRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        if (dto.Name != null)
            gameServer.Name = dto.Name;
        
        if (dto.Motto != null)
            gameServer.Motto = dto.Motto;
        
        if (dto.Description != null)
            gameServer.Description = dto.Description;
        
        await _db.SaveChangesAsync();

        return gameServer.MapToResponse(_fileService)!;
    }

    public async Task<string> UploadGameServerBannerAsync(int id, IFormFile file, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var newPath = await _fileService.ReplaceFileAsync(file, "game-server/banners", gameServer.Banner);
        gameServer.Banner = Path.GetFileName(newPath);
        await _db.SaveChangesAsync();

        return $"/game-server/banners/{gameServer.Banner}";
    }

    public async Task<string> UploadGameServerLogoAsync(int id, IFormFile file, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var newPath = await _fileService.ReplaceFileAsync(file, "game-server/logos", gameServer.Logo);
        gameServer.Logo = Path.GetFileName(newPath);
        await _db.SaveChangesAsync();

        return $"/game-server/logos/{gameServer.Logo}";
    }

    public async Task DeleteGameServerByIdAsync (int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        if (!await CheckAccessAsync(gameServer, userId, _db, true))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var gridId = gameServer.GridId;
        
        await _db.GameserverAnalytics.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverBadgeAwards.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverBlupGivens.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverButtons.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverComments.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverGalleryImages.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverImages.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverLogs.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverPlayercounts.Where(x => x.GameserverId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverPoints.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverPointsGivens.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverWealths.Where(x => x.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        await _db.GameserverRatings.Where(r => r.GameServerId == gameServer.Id).ExecuteDeleteAsync();
        
        var posts = await _db.Posts
            .Where(p => p.ServerId == gameServer.Id)
            .ToListAsync();

        var postIds = posts.Select(p => p.Id).ToList();
        if (postIds.Count > 0)
        {
            await _db.PostCommentLikes
                .Where(l => _db.PostComments.Any(c => postIds.Contains(c.PostId) && c.Id == l.CommentId))
                .ExecuteDeleteAsync();
            await _db.PostComments
                .Where(c => postIds.Contains(c.PostId))
                .ExecuteDeleteAsync();
            await _db.PostLikes.Where(l => postIds.Contains(l.PostId)).ExecuteDeleteAsync();
            await _db.PostShares.Where(s => postIds.Contains(s.PostId)).ExecuteDeleteAsync();
            await _db.PostFollows.Where(f => postIds.Contains(f.PostId)).ExecuteDeleteAsync();
            await _db.PostTags.Where(t => postIds.Contains(t.PostId)).ExecuteDeleteAsync();
            await _db.ReportedPosts.Where(r => postIds.Contains(r.PostId)).ExecuteDeleteAsync();
        }
        
        _db.Posts.RemoveRange(posts);
        _db.Gameservers.Remove(gameServer);
        await _db.SaveChangesAsync();
        
        await _db.GameserverGrids.Where(x => x.Id == gridId).ExecuteDeleteAsync();
    }

    #endregion

    #region Ratings & Reviews

    public async Task RateAsync(int id, RateGameServerRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var existingRating = await _db.GameserverRatings
            .FirstOrDefaultAsync(r => r.GameServerId == gameServer.Id && r.UserId == userId);

        if (existingRating != null)
            throw new DuplicateNameException(_messages.Error.ALREADY_RATED);

        var newRating = new GameserverRating
        {
            GameServerId = gameServer.Id,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            Date = DateTime.UtcNow
        };

        _db.GameserverRatings.Add(newRating);
        await _db.SaveChangesAsync();

        if (gameServer.UserId != userId)
        {
            var ratingUser = await _db.Users.FindAsync(userId);
            var actorName = ratingUser?.Username ?? "Unknown";

            await _notificationInternal.SendNotificationAsync(
                targetUserId: gameServer.UserId,
                type: NotificationType.System,
                title: "Új értékelés érkezett!",
                body: $"{actorName} értékelte a(z) '{gameServer.Name}' játékszerveredet ({dto.Rating} csillag).",
                data: new RatingOnGameServerData
                {
                    Path = $"/game-server/{gameServer.Id}",
                    ServerId = gameServer.Id.ToString(),
                    ActorUsername = actorName
                }
            );
        }
    }

    public async Task<bool> ToggleRatingLikeAsync(int ratingId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var existingLike = await _db.GameserverRatingLikes
            .FirstOrDefaultAsync(l => l.GameserverRatingId == ratingId && l.UserId == userId);

        if (existingLike != null)
        {
            _db.GameserverRatingLikes.Remove(existingLike);
            await _db.SaveChangesAsync();
            return false;
        }

        var newLike = new GameserverRatingLike
        {
            GameserverRatingId = ratingId,
            UserId = userId
        };

        _db.GameserverRatingLikes.Add(newLike);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task DeleteRatingAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        var existingRating = await _db.GameserverRatings
            .FirstOrDefaultAsync(r => r.GameServerId == gameServer.Id && r.UserId == userId);

        if (existingRating is null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        _db.GameserverRatings.Remove(existingRating);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Custom Buttons

    public async Task<object> AddButtonAsync(int id, GameServerButtonRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers
            .Include(g => g.GameserverButtons)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var maxLinks = 2 + gameServer.PurchasedLinkSlots;

        if (gameServer.GameserverButtons.Count >= maxLinks)
            throw new InvalidOperationException(_messages.Error.MAX_SLOTS_REACHED);

        if (!Uri.TryCreate(dto.Url, UriKind.Absolute, out _))
            throw new BadHttpRequestException(_messages.Error.INVALID_URL);

        var button = new GameserverButton
        {
            GameServerId = id,
            Text = dto.Text.Trim(),
            Url = dto.Url.Trim()
        };

        _db.GameserverButtons.Add(button);
        await _db.SaveChangesAsync();

        return new
        {
            button = button.MapToResponse(),
            totalCount = gameServer.GameserverButtons.Count + 1,
            maxSlots = maxLinks
        };
    }

    public async Task DeleteButtonAsync(int id, int buttonId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var button = await _db.GameserverButtons
            .FirstOrDefaultAsync(b => b.Id == buttonId && b.GameServerId == id);

        if (button is null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        _db.GameserverButtons.Remove(button);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Analytics

    public async Task<GameStatisticsResult> GetAnalyticsAsync(int id)
    {
        var gameServer = await _db.Gameservers
            .Include(g => g.Game)
            .FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var stats = await GetCachedGameStatsAsync(gameServer.Game.Name, gameServer.Ip);

        return stats;
    }

    #endregion

    #region Admin Management

    public async Task<List<object>> GetAdminsAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var isOwner = await CheckAccessAsync(gameServer, userId, _db, true);
        if (!isOwner)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var admins = await _db.GameserverAdministrators
            .Where(a => a.GameServerId == gameServer.Id)
            .Join(_db.Users,
                a => a.UserId,
                u => u.Id,
                (a, u) => new
                {
                    a.Id,
                    a.GameServerId,
                    a.UserId,
                    a.AccessLevel,
                    a.Date,
                    user = new
                    {
                        u.Id,
                        u.Username,
                        u.Email
                    }
                })
            .ToListAsync();
        
        if (admins.Count <= 0)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);
        
        return admins.Cast<object>().ToList();
    }

    public async Task<object> AddAdminAsync(int id, AddGameServerAdminRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var userDb = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var isOwner = await CheckAccessAsync(gameServer, userId, _db, true);
        if (!isOwner)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        if (userDb.Email == dto.Email)
            throw new BadHttpRequestException(_messages.Error.YOU_CANT_ADD_YOURSELF);
        
        var targetUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (targetUser is null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        var alreadyAdmin = await _db.GameserverAdministrators
            .AnyAsync(a => a.GameServerId == gameServer.Id && a.UserId == targetUser.Id);
        if (alreadyAdmin)
            throw new DuplicateNameException(_messages.Error.ADMIN_ALREADY_ADDED);
        
        var newAdmin = new GameserverAdministrator
        {
            GameServerId = gameServer.Id,
            UserId = targetUser.Id,
            AccessLevel = 1,
            Date = DateTime.UtcNow
        };

        _db.GameserverAdministrators.Add(newAdmin);
        await _db.SaveChangesAsync();
        
        return new
        {
            newAdmin.Id,
            newAdmin.GameServerId,
            newAdmin.UserId,
            newAdmin.AccessLevel,
            newAdmin.Date,
            user = new
            {
                targetUser.Id,
                targetUser.Username,
                targetUser.Email
            }
        };
    }

    public async Task DeleteAdminAsync(int id, int adminId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        var isOwner = await CheckAccessAsync(gameServer, userId, _db, true);
        if (!isOwner)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var admin = await _db.GameserverAdministrators
            .FirstOrDefaultAsync(a => a.GameServerId == gameServer.Id && a.Id == adminId);
        if (admin is null)
            throw new KeyNotFoundException(_messages.Error.ADMIN_NOT_FOUND);
        
        _db.GameserverAdministrators.Remove(admin);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Discord Region

    public async Task ConnectDiscordAsync(int id, ConnectDiscordRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);
        
        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var discordServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == dto.DiscordServerId);
        if (discordServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        
        if (discordServer.UserId != userId)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        gameServer.DiscordServerId = discordServer.Id;
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Styles & Customization

    public async Task<List<UserPurchasedItemResponse>> GetGameServerStylesAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var purchasedStyles = await _db.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .Where(p => p.TargetId == id && EF.Functions.Like(p.Category.Category, "gs_%"))
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync();

        var stylesResponse = purchasedStyles.Select(ps => ps.MapToResponse()).ToList();

        return stylesResponse!;
    }

    public async Task<bool?> ToggleGameServerStyleAsync(int id, int purchaseId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var purchase = await _db.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == purchaseId && p.TargetId == id);

        if (purchase is null)
            throw new KeyNotFoundException(_messages.Error.PURCHASED_ITEM_NOT_FOUND);

        if (purchase.IsActive == true)
        {
            purchase.IsActive = false;
        }
        else
        {
            var itemType = purchase.ShopItem.Type;
            var activeToDeactivate = await _db.UserPurchasedItems
                .Include(p => p.ShopItem)
                .Where(p => p.TargetId == id && p.CategoryId == purchase.CategoryId && p.ShopItem.Type == itemType &&
                            p.IsActive == true)
                .ToListAsync();

            foreach (var item in activeToDeactivate)
            {
                item.IsActive = false;
            }

            purchase.IsActive = true;
        }

        await _db.SaveChangesAsync();

        return purchase.IsActive;
    }

    #endregion

    #region Gallery

    public async Task<List<GameServerGalleryImageResponse>> GetGalleryAsync(int id)
    {
        var exists = await _db.Gameservers.AnyAsync(g => g.Id == id);
        if (!exists)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        var images = await _db.GameserverGalleryImages
            .Where(i => i.GameServerId == id)
            .OrderBy(i => i.Order)
            .ToListAsync();

        return images.Select(img => img.MapToResponse(_fileService)).ToList()!;
    }

    public async Task<List<GameServerGalleryImageResponse>> UpdateGalleryOrderAsync(int id, UpdateGameServerGalleryOrderRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var orderedIds = dto.ImageIds.Distinct().ToList();

        var images = await _db.GameserverGalleryImages
            .Where(i => i.GameServerId == id)
            .ToListAsync();

        var validIds = images.Select(i => i.Id).ToHashSet();
        if (!orderedIds.All(validIds.Contains))
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        foreach (var image in images)
        {
            var position = orderedIds.IndexOf(image.Id);
            image.Order = position >= 0 ? position : image.Order;
        }

        await _db.SaveChangesAsync();

        var updatedImages = images
            .OrderBy(i => i.Order)
            .Select(img => img.MapToResponse(_fileService))
            .ToList();

        return updatedImages!;
    }

    public async Task<GameServerGalleryImageResponse> UploadGalleryImageAsync(int id, IFormFile file, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var currentCount = await _db.GameserverGalleryImages.CountAsync(i => i.GameServerId == id);
        var maxSlots = 2 + gameServer.PurchasedGallerySlots;

        if (currentCount >= maxSlots)
            throw new InvalidOperationException(_messages.Error.MAX_SLOTS_REACHED);
        
        var path = await _fileService.UploadFileAsync(file, "game-server/gallery");

        var image = new GameserverGalleryImage
        {
            GameServerId = id,
            Path = Path.GetFileName(path),
            Order = currentCount,
            UploadedAt = DateTime.UtcNow
        };

        _db.GameserverGalleryImages.Add(image);
        await _db.SaveChangesAsync();

        return image.MapToResponse(_fileService)!;
    }

    public async Task DeleteGalleryImageAsync(int id, int imageId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var image = await _db.GameserverGalleryImages.FirstOrDefaultAsync(i => i.Id == imageId && i.GameServerId == id);
        if (image is null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);
        
        var imagePath = image.Path.Contains('/') || image.Path.Contains('\\')
            ? image.Path
            : $"game-server/gallery/{image.Path}";
        await _fileService.DeleteFileAsync(imagePath);

        _db.GameserverGalleryImages.Remove(image);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Grid Layout

    public async Task<GameServerGridResponse> GetGridAsync(int id)
    {
        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        var grid = await EnsureGridAsync(gameServer);

        return grid.MapToResponse()!;
    }

    public async Task<GameServerGridResponse> UpdateGridAsync(int id, UpdateGameServerGridRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var grid = await EnsureGridAsync(gameServer);

        var positions = new[] { dto.ServerStatus, dto.AboutServer, dto.News, dto.Gallery, dto.SendBlupsPanel, dto.Links };

        var isValidPermutation = positions.Distinct().Count() == 6 && positions.All(p => p is >= 1 and <= 6);
        if (!isValidPermutation)
            throw new BadHttpRequestException(_messages.Error.INVALID_GRID_ORDER);

        grid.ServerStatusPosition = dto.ServerStatus;
        grid.AboutServerPosition = dto.AboutServer;
        grid.NewsPosition = dto.News;
        grid.GalleryPosition = dto.Gallery;
        grid.SendBlupsPanelPosition = dto.SendBlupsPanel;
        grid.LinksPosition = dto.Links;

        await _db.SaveChangesAsync();

        return grid.MapToResponse()!;
    }

    #endregion

    #region Badges

    private const int BaseBadgeSlots = 3;

    public async Task<object> GetGameServerBadgesAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
        
        var maxSlots = BaseBadgeSlots + gameServer.PurchasedBadgeSlots;

        var awards = await _db.GameserverBadgeAwards
            .Include(a => a.Badge)
            .Where(a => a.GameServerId == id)
            .ToListAsync();

        var activeAwardIds = awards
            .Where(a => a.IsActive)
            .OrderBy(a => a.Position)
            .Take(maxSlots)
            .Select(a => a.Id)
            .ToHashSet();

        foreach (var award in awards)
        {
            if (award.IsActive && !activeAwardIds.Contains(award.Id))
            {
                award.IsActive = false;
            }
        }

        var badges = awards
            .OrderBy(a => a.IsActive ? a.Position : int.MaxValue)
            .ThenByDescending(a => a.AwardedAt)
            .Select(a => a.MapToResponse(_fileService))
            .Where(b => b != null)
            .Cast<GameServerBadgeResponse>()
            .ToList();

        return new
        {
            badges,
            maxSlots = BaseBadgeSlots + gameServer.PurchasedBadgeSlots
        };
    }

    public async Task<List<GameServerBadgeResponse>> UpdateGameServerBadgesAsync(int id, UpdateGameServerBadgesRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == id);
        if (gameServer is null)
            throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

        if (!await CheckAccessAsync(gameServer, userId, _db, false))
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        var orderedIds = dto.BadgeAwardIds.Distinct().ToList();

        var maxSlots = BaseBadgeSlots + gameServer.PurchasedBadgeSlots;
        if (orderedIds.Count > maxSlots)
            throw new DuplicateNameException(_messages.Error.MAX_SLOTS_REACHED);

        var awards = await _db.GameserverBadgeAwards
            .Include(a => a.Badge)
            .Where(a => a.GameServerId == id)
            .ToListAsync();

        var validIds = awards.Select(a => a.Id).ToHashSet();
        if (!orderedIds.All(validIds.Contains))
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        foreach (var award in awards)
        {
            var position = orderedIds.IndexOf(award.Id);
            award.IsActive = position >= 0;
            award.Position = position >= 0 ? position : 0;
        }

        await _db.SaveChangesAsync();

        var badges = awards
            .Where(a => a.IsActive)
            .OrderBy(a => a.Position)
            .Select(a => a.MapToResponse(_fileService))
            .Where(b => b != null)
            .Cast<GameServerBadgeResponse>()
            .ToList();

        return badges;
    }

    #endregion

    #region Helpers

    private static int? GetUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                      ?? user.FindFirst("sub")?.Value;

        return int.TryParse(idClaim, out var id) ? id : null;
    }
    
    private static int GetRequiredUserId(ClaimsPrincipal user)
    {
        var id = GetUserId(user);
        if (!id.HasValue) throw new UnauthorizedAccessException();
        return id.Value;
    }
    
    private static async Task<List<Gameserver>> FetchGameServersAsync(IQueryable<Gameserver> query, int page, int pageSize)
    {
        if (page < 1) page = 1;
 
        return await query
            .AsSplitQuery()
            .OrderByDescending(g => g.GameserverRatings.Any())
            .ThenByDescending(g => g.GameserverRatings.Average(r => (double?)r.Rating) ?? 0)
            .ThenByDescending(g => g.GameserverRatings.Count)
            .ThenBy(g => g.CreatedAt)
            .ThenBy(g => g.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(g => g.Game)
            .Include(g => g.User)
            .Include(g => g.GameserverButtons)
            .Include(g => g.GameserverRatings)
            .ThenInclude(r => r.User)
            .Include(g => g.GameserverRatings)
            .ThenInclude(r => r.Likes)
            .ThenInclude(r => r.User)
            .Include(g => g.GameserverComments)
            .ThenInclude(c => c.User)
            .Include(g => g.GameserverComments)
            .ThenInclude(c => c.GameserverCommentLikes)
            .Include(g => g.GameserverGalleryImages)
            .ToListAsync();
    }

    public static async Task<bool> CheckAccessAsync(Gameserver g, int userId, AppDbContext db, bool justOwner)
    {
        var isOwner = g.UserId == userId;
        var isAdmin = !justOwner && await db.GameserverAdministrators
            .AnyAsync(a => a.GameServerId == g.Id && a.UserId == userId);
        
        return isOwner || (!justOwner && isAdmin);
    }

    private async Task<Dictionary<int, int>> GetTopRatedServerRanksAsync(int take = 5)
    {
        var topIds = await _db.GameserverRatings
            .GroupBy(r => r.GameServerId)
            .Select(g => new { ServerId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
            .OrderByDescending(x => x.Avg)
            .ThenByDescending(x => x.Count)
            .Take(take)
            .Select(x => x.ServerId)
            .ToListAsync();

        return topIds
            .Select((serverId, index) => new KeyValuePair<int, int>(serverId, index + 1))
            .ToDictionary(x => x.Key, x => x.Value);
    }

    private async Task<GameserverGrid> EnsureGridAsync(Gameserver gameServer)
    {
        var grid = await _db.GameserverGrids.FirstOrDefaultAsync(g => g.Id == gameServer.GridId);
        if (grid != null)
            return grid;

        grid = new GameserverGrid
        {
            ServerStatusPosition = 1,
            AboutServerPosition = 2,
            NewsPosition = 3,
            GalleryPosition = 4,
            SendBlupsPanelPosition = 5,
            LinksPosition = 6
        };

        _db.GameserverGrids.Add(grid);
        await _db.SaveChangesAsync();

        gameServer.GridId = grid.Id;
        await _db.SaveChangesAsync();

        return grid;
    }

    private async Task<Dictionary<int, GameserverGrid>> EnsureGridsAsync(List<Gameserver> gameServers)
    {
        var gridIds = gameServers.Select(g => g.GridId).ToList();
        var existingGrids = await _db.GameserverGrids
            .Where(g => gridIds.Contains(g.Id))
            .ToListAsync();

        var gridsByServerId = new Dictionary<int, GameserverGrid>();

        foreach (var server in gameServers)
        {
            var grid = existingGrids.FirstOrDefault(g => g.Id == server.GridId);

            if (grid is null)
            {
                grid = new GameserverGrid
                {
                    ServerStatusPosition = 1,
                    AboutServerPosition = 2,
                    NewsPosition = 3,
                    GalleryPosition = 4,
                    SendBlupsPanelPosition = 5,
                    LinksPosition = 6
                };

                _db.GameserverGrids.Add(grid);
                await _db.SaveChangesAsync();

                server.GridId = grid.Id;
            }

            gridsByServerId[server.Id] = grid;
        }

        await _db.SaveChangesAsync();

        return gridsByServerId;
    }

    private async Task<GameStatisticsResult> GetCachedGameStatsAsync(string gameName, string ip)
    {
        if (string.IsNullOrWhiteSpace(ip)) return GameStatisticsResult.Fail();

        var cacheKey = $"game_stats_{gameName.ToLower()}_{ip.Trim()}";

        try
        {
            var cachedData = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedData))
            {
                var cachedResult = System.Text.Json.JsonSerializer.Deserialize<GameStatisticsResult>(cachedData);
                if (cachedResult != null) return cachedResult;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WRN] Redis read error/timeout: {ex.Message}");
        }

        var stats = await _gameStatisticService.GetStatsAsync(gameName, ip);

        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3)
            };
            await _cache.SetStringAsync(cacheKey, System.Text.Json.JsonSerializer.Serialize(stats), options);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WRN] Redis write error/timeout: {ex.Message}");
        }

        return stats;
    }

    #endregion
}