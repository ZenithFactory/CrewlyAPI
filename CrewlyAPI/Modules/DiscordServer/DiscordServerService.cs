using System.Data;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.DiscordServer.Requests;
using CrewlyAPI.Modules.Post;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.DiscordServer;

public class DiscordServerService : IDiscordServerService
{
    #region Fields & Constructor

    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();
    private readonly IFileService _fileService;
    private readonly IDistributedCache _cache;
    private readonly INotificationInternalService _notificationInternal;
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10),
        DefaultRequestHeaders = { { "User-Agent", "CrewlyAPI (jatekoskereso.official@gmail.com)" } }
    };
    
    public DiscordServerService(AppDbContext db, TokenService tokenService, IFileService fileService, IDistributedCache cache, INotificationInternalService notificationInternal)
    {
        _db = db;
        _tokenService = tokenService;
        _fileService = fileService;
        _cache = cache;
        _notificationInternal = notificationInternal;
    }

    #endregion

    #region Server CRUD Operations

    public async Task<List<DcServerDetailedResponse>> GetDiscordServersAsync(int page, ClaimsPrincipal? user)
    {
        var userId = user != null ? GetUserId(user) : null;

        var servers = await GetDiscordServerListQuery(page).ToListAsync();
        if (servers.Count <= 0)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
    
        var topRatedIds = await GetTopRatedDiscordServerIdsAsync();
    
        var discordTasks = servers.Select(async s => new
        {
            ServerId = s.Id,
            Data = await GetDiscordServerDataAsync(s.DiscordInvite)
        }).ToList();
    
        var resolvedDiscordData = await Task.WhenAll(discordTasks);
        var serversDatas = resolvedDiscordData.ToDictionary(x => x.ServerId, x => x.Data);
    
        var activeStylesQuery = await _db.UserPurchasedItems
            .Include(pi => pi.ShopItem)
            .Include(pi => pi.Category)
            .Where(pi => pi.IsActive == true && EF.Functions.Like(pi.Category.Category, "dc_%"))
            .ToListAsync();

        var activeStyles = activeStylesQuery
            .GroupBy(pi => pi.TargetId)
            .ToDictionary(g => g.Key, g => g.Select(pi => new ActiveStyleResponse
            {
                ItemKey = pi.ShopItem.ItemKey,
                Type = pi.ShopItem.Type,
                Category = pi.Category.Category,
                Name = pi.ShopItem.Name,
                Description = pi.ShopItem.Description ?? "",
                CustomData = pi.CustomData
            }).ToList());
    
        var serverIds = servers.Select(s => s.Id).ToList();
    
        var newsQuery = PostService.FetchPostsAsync(_db.Posts)
            .Where(p => p.DiscordId != null && serverIds.Contains(p.DiscordId.Value));

        var allNews = await newsQuery.ToListAsync();

        var response = servers
            .Select(s => {
                var rankIndex = topRatedIds.IndexOf(s.Id);
                int? topRank = rankIndex != -1 ? rankIndex + 1 : null;
                var serverNews = allNews.Where(n => n.DiscordId == s.Id).ToList();

                return s.MapToDetailedResponse(
                    _fileService,
                    serversDatas.GetValueOrDefault(s.Id),
                    userId,
                    activeStyles.GetValueOrDefault(s.Id, []),
                    serverNews,
                    topRank);
            })
            .ToList();

        return response!;
    }

    public async Task<DcServerDetailedResponse> GetDiscordServerByIdAsync(int id, ClaimsPrincipal? user)
    {
        var userId = user != null ? GetUserId(user) : null;
        
        var server = await GetDiscordServerSingleQuery(id).FirstOrDefaultAsync();
        if (server == null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        
        var topRatedIds = await GetTopRatedDiscordServerIdsAsync();
        var rankIndex = topRatedIds.IndexOf(server.Id);
        int? topRank = rankIndex != -1 ? rankIndex + 1 : null;
        
        var discordData = await GetDiscordServerDataAsync(server.DiscordInvite, isDcServerCreation: false);
        
        var activeStyles = await _db.UserPurchasedItems
            .Include(pi => pi.ShopItem)
            .Include(pi => pi.Category)
            .Where(pi => pi.TargetId == id && pi.IsActive == true && EF.Functions.Like(pi.Category.Category, "dc_%"))
            .Select(pi => new ActiveStyleResponse
            {
                ItemKey = pi.ShopItem.ItemKey,
                Type = pi.ShopItem.Type,
                Category = pi.Category.Category,
                Name = pi.ShopItem.Name,
                Description = pi.ShopItem.Description ?? "",
                CustomData = pi.CustomData
            })
            .ToListAsync();
        
        var newsQuery = PostService.FetchPostsAsync(_db.Posts)
            .Where(p => p.DiscordId == server.Id);

        var allNews = await newsQuery.ToListAsync();
        
        return server.MapToDetailedResponse(
            _fileService,
            discordData,
            userId,
            activeStyles,
            allNews,
            topRank)!;
    }
    
    public async Task<List<DcServerCategoryResponse?>> GetDiscordServerCategoriesAsync()
    {
        return await _db.DcServerCategories
            .AsNoTracking()
            .Select(c => c.MapToResponse())
            .ToListAsync() ?? [];
    }

    public async Task CreateDiscordServerAsync(CreateDiscordServerRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var hasDcServer = await _db.DcServers.AnyAsync(s => s.UserId == userId);
        if (hasDcServer)
            throw new DuplicateNameException(_messages.Error.USER_ALREADY_HAS_DISCORD_SERVER);
        
        var isInviteAlreadyExist = await _db.DcServers.AnyAsync(s => s.DiscordInvite == dto.DiscordInvite);
        if (isInviteAlreadyExist)
            throw new DuplicateNameException(_messages.Error.ALREADY_EXISTS);

        var discordData = await GetDiscordServerDataAsync(dto.DiscordInvite, true);
        if (discordData.MemberCount == 0 && string.IsNullOrWhiteSpace(discordData.GuildName))
            throw new BadHttpRequestException(_messages.Error.INVALID_DISCORD_INVITE_LINK);

        var guildAlreadyExists = await _db.DcServers.FirstOrDefaultAsync(s => s.DiscordGuildId == discordData.GuildId);
        if (guildAlreadyExists != null)
            throw new DuplicateNameException(_messages.Error.ALREADY_EXISTS);

        var partnerCode = _tokenService.GeneratePartnerCode();
        
        var categoryExists = await _db.DcServerCategories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
            throw new BadHttpRequestException(_messages.Error.INVALID_CATEGORY);

        var newDcServer = new DcServer
        {
            DiscordInvite = dto.DiscordInvite,
            DiscordGuildId = discordData.GuildId,
            DiscordGuildName = discordData.GuildName,
            DiscordGuildIcon = discordData.GuildIcon,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            UserId = userId,
            PartnerCode = partnerCode,
            Date = DateTime.UtcNow,
            DcServerGrid = new DcServerGrid()
        };
        
        _db.DcServers.Add(newDcServer);
        await _db.SaveChangesAsync();

        var newDcServerPost = new Models.Post
        {
            UserId = userId,
            Body = $"Megnyitott a {newDcServer.DiscordGuildName} legújabb Discord szervere! Csatlakozz te is, és légy része egy új közösségnek!",
            Type = "discord",
            Date = DateTime.UtcNow,
            LastModified = DateTime.UtcNow,
            DiscordId = newDcServer.Id
        };
        
        _db.Posts.Add(newDcServerPost);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateDiscordServerAsync(UpdateDiscordServerRequest dto, ClaimsPrincipal user, int id)
    {
        var userId = GetRequiredUserId(user);

        var dcServer = await _db.DcServers
            .Include(x => x.DcServerBadges)
            .Include(x => x.DcServerThemes)
            .Include(x => x.DcServerRatings)
            .FirstOrDefaultAsync(ds => ds.Id == id) ;
        if (dcServer == null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

        if (dcServer.UserId != userId)
            throw new ForbiddenException(_messages.Error.NOT_YOURS);

        if (dto.Badges != null)
        {
            var existingBadgeIds = await _db.DcServerBadges
                .Where(b => dto.Badges.Contains(b.Id))
                .Select(b => b.Id)
                .ToListAsync();

            if (existingBadgeIds.Count != dto.Badges.Count)
                throw new KeyNotFoundException(_messages.Error.BADGE_NOT_FOUND);

            _db.DcServerBadges.RemoveRange(dcServer.DcServerBadges);

            foreach (var badgeId in dto.Badges)
            {
                dcServer.DcServerBadges.Add(new DcServerBadge
                {
                    BadgeId = badgeId,
                    Visible = true,
                    Date = DateTime.UtcNow
                });
            }
        }

        if (dto.DiscordLink != null)
        {
            var isInviteAlreadyExist = await _db.DcServers.AnyAsync(s => s.DiscordInvite == dto.DiscordLink);
            if (isInviteAlreadyExist)
                throw new DuplicateNameException(_messages.Error.DC_SERVER_INVITE_LINK_ALREADY_EXISTS);
            
            var discordData = await GetDiscordServerDataAsync(dto.DiscordLink, true);
            if (discordData.MemberCount == 0 && string.IsNullOrWhiteSpace(discordData.GuildName))
                throw new BadHttpRequestException(_messages.Error.INVALID_DISCORD_INVITE_LINK);

            dcServer.DiscordInvite = dto.DiscordLink;
        }

        if (dto.Description != null) dcServer.Description = dto.Description;

        if (dto.CategoryId != null)
        {
            var categoryExists = await _db.DcServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                throw new BadHttpRequestException(_messages.Error.INVALID_CATEGORY);

            dcServer.CategoryId = (int)dto.CategoryId;
        }

        if (dto.ThemeId != null)
        {
            var theme = await _db.DcServerThemes.AnyAsync(c => c.Id == dto.ThemeId);

            if (!theme)
                throw new BadHttpRequestException(_messages.Error.INVALID_THEME);
            
            _db.DcServerThemes.RemoveRange(dcServer.DcServerThemes);

            var newTheme = new DcServerTheme
            {
                DcserverId = dcServer.Id,
                DcserverThemeId = (int)dto.ThemeId,
                Datet = DateTime.UtcNow,
                Visible = true
            };
            
            dcServer.DcServerThemes.Add(newTheme);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<string> UploadDiscordServerBannerAsync(int id, IFormFile file, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var dcServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        
        if (dcServer.UserId != userId)
            throw new ForbiddenException(_messages.Error.NOT_YOURS);
        
        var newPath = await _fileService.ReplaceFileAsync(file, "discord-server/banner", dcServer.BannerUrl);
        dcServer.BannerUrl = newPath;
        await _db.SaveChangesAsync();

        return dcServer.BannerUrl;
    }

    public async Task DeleteDiscordServerAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var dcServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == id);
        if (dcServer == null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        
        if (dcServer.UserId != userId)
            throw new ForbiddenException(_messages.Error.NOT_YOURS);
        
        if (!string.IsNullOrWhiteSpace(dcServer.BannerUrl) && dcServer.BannerUrl != "DefaultServerBanner.webp") 
            await _fileService.DeleteFileAsync(dcServer.BannerUrl);
        
        await _db.DcServerBadges
            .Where(b => b.DcserverId == dcServer.Id)
            .ExecuteDeleteAsync();

        await _db.DcServerThemes
            .Where(t => t.DcserverId == dcServer.Id)
            .ExecuteDeleteAsync();

        await _db.DcServerRatings
            .Where(r => r.DiscordServerId == dcServer.Id)
            .ExecuteDeleteAsync();

        var commentIds = await _db.DcServerComments
            .Where(c => c.DcserverId == dcServer.Id)
            .Select(c => c.Id)
            .ToListAsync();

        await _db.DcServerCommentLikes
            .Where(l => commentIds.Contains(l.CommentId))
            .ExecuteDeleteAsync();

        await _db.DcServerComments
            .Where(c => c.DcserverId == dcServer.Id)
            .ExecuteDeleteAsync();

        await _db.DcServerWealths
            .Where(w => w.DcserverId == dcServer.Id)
            .ExecuteDeleteAsync();

        var postIds = await _db.Posts
            .Where(p => p.DiscordId == dcServer.Id)
            .Select(p => p.Id)
            .ToListAsync();

        var postCommentIds = await _db.PostComments
            .Where(c => postIds.Contains(c.PostId))
            .Select(c => c.Id)
            .ToListAsync();

        await _db.PostCommentLikes
            .Where(l => postCommentIds.Contains(l.CommentId))
            .ExecuteDeleteAsync();

        await _db.PostComments
            .Where(c => postIds.Contains(c.PostId))
            .ExecuteDeleteAsync();

        await _db.PostLikes
            .Where(l => postIds.Contains(l.PostId))
            .ExecuteDeleteAsync();

        await _db.PostShares
            .Where(s => postIds.Contains(s.PostId))
            .ExecuteDeleteAsync();

        await _db.PostTags
            .Where(t => postIds.Contains(t.PostId))
            .ExecuteDeleteAsync();

        await _db.ReportedPosts
            .Where(r => postIds.Contains(r.PostId))
            .ExecuteDeleteAsync();

        await _db.PostFollows
            .Where(f => postIds.Contains(f.PostId))
            .ExecuteDeleteAsync();

        await _db.Posts
            .Where(p => postIds.Contains(p.Id))
            .ExecuteDeleteAsync();
        
        _db.DcServers.Remove(dcServer);
        await _db.SaveChangesAsync();
    }

    public async Task RateDiscordServerAsync(RateDiscordServerRequest dto, int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        
        var dcServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);
        
        var ratingGiven = await _db.DcServerRatings.FirstOrDefaultAsync(r => r.DiscordServerId == dcServer.Id && r.UserId == userId);
        if (ratingGiven != null)
            throw new DuplicateNameException(_messages.Error.ALREADY_RATED);
        
        var newRating = new DcServerRating
        {
            DiscordServerId = dcServer.Id,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            Date = DateTime.UtcNow
        };
            
        _db.DcServerRatings.Add(newRating);
        await _db.SaveChangesAsync();

        if (dcServer.UserId != userId)
        {
            var ratingUser = await _db.Users.FindAsync(userId);
            var actorName = ratingUser?.Username ?? "Unknown";

            await _notificationInternal.SendNotificationAsync(
                targetUserId: dcServer.UserId,
                type: NotificationType.System,
                title: "Új értékelés érkezett!",
                body: $"{actorName} értékelte a(z) '{dcServer.DiscordGuildName}' Discord szerveredet ({dto.Rating} csillag).",
                data: new RatingOnDiscordServerData
                {
                    Path = $"/discord-server/{dcServer.Id}",
                    ServerId = dcServer.Id.ToString(),
                    ActorUsername = actorName
                }
            );
        }
    }

    public async Task DeleteRatingAsync(int rateId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var rating = await _db.DcServerRatings.FirstOrDefaultAsync(r => r.Id == rateId)
            ?? throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        var isModerator = user.HasClaim("moderator", "1");
        if (rating.UserId != userId && !isModerator)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);

        _db.DcServerRatings.Remove(rating);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleRatingLikeAsync(int rateId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var existingLike = await _db.DcServerRatingLikes
            .FirstOrDefaultAsync(l => l.DcServerRatingId == rateId && l.UserId == userId);
        
        if (existingLike != null)
        {
            _db.DcServerRatingLikes.Remove(existingLike);
            await _db.SaveChangesAsync();

            return false;
        }

        var newLike = new DcServerRatingLike
        {
            DcServerRatingId = rateId,
            UserId = userId
        };

        _db.DcServerRatingLikes.Add(newLike);
        await _db.SaveChangesAsync();

        return true;
    }

    #endregion

    #region Grid & Styles Customization

    public async Task<DcServerGridResponse> GetDiscordServerGridAsync(int id)
    {
        var dcServer = await _db.DcServers
            .Include(x => x.DcServerGrid)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

        var grid = dcServer.DcServerGrid ?? new DcServerGrid();

        return grid.MapToResponse()!;
    }

    public async Task<DcServerGridResponse> UpdateDiscordServerGridAsync(int id, UpdateDiscordServerGridRequest req, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var dcServer = await _db.DcServers
            .Include(x => x.DcServerGrid)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

        if (dcServer.UserId != userId)
            throw new ForbiddenException(_messages.Error.NOT_YOURS);

        dcServer.DcServerGrid ??= new DcServerGrid();

        var values = new[]
        {
            req.ServerInfoCard ?? dcServer.DcServerGrid.ServerInfoCard,
            req.NewsCard ?? dcServer.DcServerGrid.NewsCard,
            req.RatingCard ?? dcServer.DcServerGrid.RatingCard,
            req.SendBlupCard ?? dcServer.DcServerGrid.SendBlupCard,
            req.CommentsCard ?? dcServer.DcServerGrid.CommentsCard
        };

        if (values.Any(v => v is < 1 or > 5))
            throw new BadHttpRequestException(_messages.Error.DC_SERVER_CARD_POSITIONS_MUST_BE_BETWEEN_1_AND_5);

        if (values.Distinct().Count() != values.Length)
            throw new BadHttpRequestException(_messages.Error.DC_SERVER_CARD_POSITIONS_MUST_BE_UNIQUE);

        if (req.ServerInfoCard.HasValue) dcServer.DcServerGrid.ServerInfoCard = (int)req.ServerInfoCard;
        if (req.NewsCard.HasValue) dcServer.DcServerGrid.NewsCard = (int)req.NewsCard;
        if (req.RatingCard.HasValue) dcServer.DcServerGrid.RatingCard = (int)req.RatingCard;
        if (req.SendBlupCard.HasValue) dcServer.DcServerGrid.SendBlupCard = (int)req.SendBlupCard;
        if (req.CommentsCard.HasValue) dcServer.DcServerGrid.CommentsCard = (int)req.CommentsCard;

        await _db.SaveChangesAsync();

        return dcServer.DcServerGrid.MapToResponse()!;
    }
    
    public async Task<List<UserPurchasedItemResponse?>> GetDiscordServerStylesAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var dcServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

        if (!CheckAccess(dcServer, userId))
            throw new ForbiddenException(_messages.Error.NOT_YOURS);

        var purchasedStyles = await _db.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .Where(p => p.TargetId == id && EF.Functions.Like(p.Category.Category, "dc_%"))
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync();

        var stylesResponse = purchasedStyles.Select(ps => ps.MapToResponse()).ToList();

        return stylesResponse;
    }

    public async Task<bool?> ToggleDiscordServerStyleAsync(int id, int purchaseId, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var dcServer = await _db.DcServers.FirstOrDefaultAsync(d => d.Id == id);
        if (dcServer is null)
            throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

        if (!CheckAccess(dcServer, userId))
            throw new ForbiddenException(_messages.Error.NOT_YOURS);

        var purchase = await _db.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == purchaseId && p.TargetId == id);

        if (purchase is null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        if (purchase.IsActive == true)
        {
            purchase.IsActive = false;
        }
        else
        {
            var itemType = purchase.ShopItem.Type;
            var activeToDeactivate = await _db.UserPurchasedItems
                .Include(p => p.ShopItem)
                .Where(p => p.TargetId == id && p.CategoryId == purchase.CategoryId && p.ShopItem.Type == itemType && p.IsActive == true)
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

    #region Discord API Integration

    public async Task<DcServerDataResponse> GetDiscordServerDataAsync(string invite,
        bool isDcServerCreation = false)
    {
        if (string.IsNullOrWhiteSpace(invite))
            return new DcServerDataResponse();
        
        var trimmedInvite = invite
            .Replace("https://discord.gg/", "")
            .Replace("https://discord.com/invite/", "")
            .Trim();

        var cacheKey = $"dc_invite_{trimmedInvite}";

        var cachedData = await _cache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedResponse = JsonSerializer.Deserialize<DcServerDataResponse>(cachedData);
            if (cachedResponse != null)
                return cachedResponse;
        }

        try
        {
            var response = await HttpClient.GetAsync($"https://discord.com/api/v10/invites/{trimmedInvite}?with_counts=true");

            if (!response.IsSuccessStatusCode)
            {
                var empty = new DcServerDataResponse();
                await SetRedisCacheAsync(cacheKey, empty, TimeSpan.FromMinutes(5));
                return empty;
            }

            var data = await response.Content.ReadFromJsonAsync<DiscordInviteResponse>();

            if (isDcServerCreation && data?.ExpiresAt != null)
                throw new InvalidOperationException("NOT_PERMANENT_INVITE");

            var result = new DcServerDataResponse
            {
                MemberCount = data?.ApproximateMemberCount ?? 0,
                OnlineCount = data?.ApproximatePresenceCount ?? 0,
                GuildName = data?.Guild?.Name ?? "",
                GuildIcon = data?.Guild?.Icon != null
                    ? $"https://cdn.discordapp.com/icons/{data.Guild.Id}/{data.Guild.Icon}.png"
                    : null,
                GuildId = data?.Guild?.Id ?? ""
            };

            await SetRedisCacheAsync(cacheKey, result, TimeSpan.FromMinutes(5));
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching Discord server data: {ex.Message}");

            var errorResult = new DcServerDataResponse
            {
                MemberCount = 0,
                OnlineCount = 0,
                GuildName = "Offline",
                GuildIcon = $"{Environment.GetEnvironmentVariable("APIURL")}/user/avatars/DefaultProfilePicture.png",
                GuildId = ""
            };

            await SetRedisCacheAsync(cacheKey, errorResult, TimeSpan.FromMinutes(1));
            return errorResult;
        }
    }
    
    private async Task SetRedisCacheAsync<T>(string key, T value, TimeSpan expiration)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        };
    
        var serializedValue = JsonSerializer.Serialize(value);
        await _cache.SetStringAsync(key, serializedValue, options);
    }

    #endregion

    #region EF Queryable Helpers

    private IQueryable<DcServer> GetDiscordServerBaseQuery()
    {
        return _db.DcServers
            .Include(d => d.Category)
            .Include(d => d.DcServerBadges).ThenInclude(b => b.Badge)
            .Include(d => d.DcServerComments).ThenInclude(c => c.User)
            .Include(d => d.DcServerComments).ThenInclude(c => c.DcServerCommentLikes)
            .Include(d => d.DcServerRatings).ThenInclude(r => r.User)
            .Include(d => d.DcServerRatings).ThenInclude(x => x.Likes)
            .Include(d => d.DcServerThemes).ThenInclude(t => t.DcserverTheme)
            .Include(d => d.DcServerGrid);
    }
    
    private IQueryable<DcServer> GetDiscordServerListQuery(int page)
    {
        if (page < 1) page = 1;
        return GetDiscordServerBaseQuery()
            .OrderByDescending(d => d.Date)
            .Skip((page - 1) * 10)
            .Take(10);
    }

    private IQueryable<DcServer> GetDiscordServerSingleQuery(int id)
    {
        return GetDiscordServerBaseQuery().Where(d => d.Id == id);
    }

    #endregion

    #region Private Helpers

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
    
    private async Task<List<int>> GetTopRatedDiscordServerIdsAsync(int take = 10)
    {
        return await _db.DcServerRatings
            .GroupBy(r => r.DiscordServerId)
            .Select(g => new { ServerId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
            .OrderByDescending(x => x.Avg)
            .ThenByDescending(x => x.Count)
            .Take(take)
            .Select(x => x.ServerId)
            .ToListAsync();
    }

    private static bool CheckAccess(DcServer d, int userId) => d.UserId == userId;
    
    private async Task<List<DcServerComment>> GetCommentsAsync(int id)
    {
        var comments = await _db.DcServerComments
            .Include(c => c.User)
            .Include(c => c.DcServerCommentLikes)
            .Where(c => c.DcserverId == id)
            .ToListAsync();
        
        return comments;
    }

    #endregion
}