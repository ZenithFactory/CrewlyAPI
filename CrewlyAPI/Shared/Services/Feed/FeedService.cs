using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.Ad;
using CrewlyAPI.Modules.DiscordServer;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.Feed;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.UserInterest;

namespace CrewlyAPI.Shared.Services.Feed;

public class FeedService : IFeedService
{
    private readonly AppDbContext _db;
    private readonly IUserInterestService _userInterestService;
    private readonly IAdService _adService;
    private readonly IFileService _fileService;
    private readonly IDiscordServerService _discordServerService;

    public FeedService(AppDbContext db, IUserInterestService userInterestService, IAdService adService, IFileService fileService, IDiscordServerService discordServerService)
    {
        _db = db;
        _userInterestService = userInterestService;
        _adService = adService;
        _fileService = fileService;
        _discordServerService = discordServerService;
    }
    
    public async Task<PagedFeedItemResponse> GetFeedAsync(int page, string type, string? tags, int? gameId, string? search, string? username, ClaimsPrincipal user)
    {
        var userId = GetUserId(user);
        const int pageSize = 7;
        const bool algorithmEnabled = false;
        
        // 1. Base query with SplitQuery to prevent Cartesian explosion warnings
        IQueryable<Post> query = _db.Posts
            .AsNoTracking()
            .AsSplitQuery()
            .Where(p => !p.Deleted && !p.Suspended)
            .Where(p => !(p.Type == "server" && p.ServerId == null) &&
                        !(p.Type == "server-news" && p.ServerId == null) &&
                        !(p.Type == "discord" && p.DiscordId == null) &&
                        !(p.Type == "discord-server-news" && p.DiscordId == null))
            .Include(p => p.User)
            .Include(p => p.Game)
            .Include(p => p.Server)
            .Include(p => p.DiscordServer)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
            .Include(p => p.PostShares)
            .Include(p => p.PostComments.Where(c => !c.Deleted))
                .ThenInclude(c => c.User)
            .Include(p => p.PostComments.Where(c => !c.Deleted))
                .ThenInclude(c => c.PostCommentLikes)
            .Include(p => p.PostLikes);

        // 2. Filters
        if (!string.IsNullOrWhiteSpace(username))
            query = query.Where(p => p.User.Username == username);
        
        if (!string.IsNullOrWhiteSpace(type) && type.ToLower() != "all")
        {
            var normalizedType = type.Trim().ToLowerInvariant();
            query = query.Where(p => p.Type.ToLower() == normalizedType);
        }
        
        if (gameId.HasValue)
            query = query.Where(p => p.GameId == gameId.Value);
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchValue = search.Trim().ToLowerInvariant();
            query = query.Where(p =>
                (p.Title != null && p.Title.ToLower().Contains(searchValue)) ||
                p.Body.ToLower().Contains(searchValue) ||
                p.User.Username.ToLower().Contains(searchValue));
        }
        
        var tagList = tags?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => int.TryParse(s, out _))
            .Select(int.Parse)
            .ToList();

        if (tagList != null && tagList.Count > 0)
            query = query.Where(p => p.PostTags.Any(pt => tagList.Contains(pt.TagId)));

        // 3. Cooldown filter
        if (algorithmEnabled && userId.HasValue && string.IsNullOrWhiteSpace(username))
        {
            var cooldownCutoff = DateTime.UtcNow.AddHours(int.Parse(Environment.GetEnvironmentVariable("COOLDOWN_CUTOFF") ?? "24") * -1);
            var recentSeenPostIds = await _db.UserSeenPosts
                .AsNoTracking()
                .Where(s => s.UserId == userId.Value && s.SeenAt >= cooldownCutoff)
                .Select(s => s.PostId)
                .ToListAsync();

            if (recentSeenPostIds.Any())
                query = query.Where(p => !recentSeenPostIds.Contains(p.Id));
        }

        // 4. Interest Points Check
        var userTagWeights = algorithmEnabled && userId.HasValue && string.IsNullOrWhiteSpace(username)
            ? await _userInterestService.GetUserTagWeightsAsync(userId.Value)
            : new Dictionary<int, float>();

        var totalInterestWeight = userTagWeights.Values.Sum();
        bool usePersonalizedAlgorithm = algorithmEnabled && userId.HasValue && string.IsNullOrWhiteSpace(username) && totalInterestWeight >= 100;

        List<Post> pagedPosts;
        bool hasMore;

        if (!usePersonalizedAlgorithm)
        {
            // --- CHRONOLOGICAL FEED (Default strictly by Date DESC) ---
            var rawPosts = await query
                .OrderByDescending(p => p.Date)
                .Skip((Math.Max(page, 1) - 1) * pageSize)
                .Take(pageSize + 1)
                .ToListAsync();

            hasMore = rawPosts.Count > pageSize;
            pagedPosts = rawPosts.Take(pageSize).ToList();
        }
        else
        {
            // --- PERSONALIZED FEED (Only when Interest Points >= 100) ---
            // Fetch newest 150 candidate posts to avoid legacy content overriding
            var candidatePosts = await query
                .OrderByDescending(p => p.Date)
                .Take(150)
                .ToListAsync();

            var rankedPosts = candidatePosts
                .Select(p =>
                {
                    float multiplier = 1.0f;
                    foreach (var pt in p.PostTags)
                    {
                        if (userTagWeights.TryGetValue(pt.TagId, out var weight))
                            multiplier += weight * 0.1f;
                    }

                    return new { Post = p, Score = p.BaseScore * multiplier };
                })
                .OrderByDescending(x => x.Score)
                .Select(x => x.Post)
                .ToList();

            var paged = rankedPosts
                .Skip((Math.Max(page, 1) - 1) * pageSize)
                .Take(pageSize + 1)
                .ToList();

            hasMore = paged.Count > pageSize;
            pagedPosts = paged.Take(pageSize).ToList();
        }

        // 5. Record Seen Posts
        if (algorithmEnabled && userId.HasValue && pagedPosts.Any())
            await RecordSeenPostsAsync(userId.Value, pagedPosts.Select(p => p.Id));

        // 6. Ad Injection and Response Mapping
        List<FeedItemResponse> responses = [];
        var ad = await _adService.GetAdAsync();
        var adPosition = Random.Shared.Next(0, pagedPosts.Count + 1);
        var discordDataByInvite = (await Task.WhenAll(
                pagedPosts
                    .Where(p => p.DiscordServer != null)
                    .Select(p => p.DiscordServer!.DiscordInvite)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(async invite => new
                    {
                        Invite = invite,
                        Data = await _discordServerService.GetDiscordServerDataAsync(invite)
                    })))
            .ToDictionary(x => x.Invite, x => x.Data, StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < pagedPosts.Count; i++)
        {
            if (i == adPosition && ad != null)
            {
                var adResponse = ad.MapToResponse(_fileService);
                if (adResponse != null) responses.Add(adResponse.MapToFeed());
            }

            var p = pagedPosts[i];
            p.Views++;

            var discordData = p.DiscordServer != null &&
                              discordDataByInvite.TryGetValue(p.DiscordServer.DiscordInvite, out var data)
                ? data
                : null;
            var detailedPost = p.MapToDetailedResponse(_fileService, userId, discordData);
            if (detailedPost != null)
                responses.Add(detailedPost.MapToFeed());
        }

        await _db.SaveChangesAsync();

        return new PagedFeedItemResponse
        {
            Posts = responses,
            HasMore = hasMore
        };
    }

    public async Task RecalculatePostBaseScoresAsync()
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-28);
        var now = DateTime.UtcNow;

        // Reset BaseScore to 0 for posts older than 28 days so legacy scores don't corrupt ordering
        await _db.Posts
            .Where(p => p.Date < cutoffDate && p.BaseScore != 0)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.BaseScore, 0f));

        var items = await _db.Posts
            .Where(p => p.Date >= cutoffDate)
            .Select(p => new
            {
                Post = p,
                LikesCount = p.PostLikes.Count(),
                CommentsCount = p.PostComments.Count()
            })
            .ToListAsync();
        
        foreach (var item in items)
        {
            var hoursOld = Math.Max(0, (now - item.Post.Date).TotalHours);
            var score = (item.LikesCount + (item.CommentsCount * 2) + 1) / Math.Pow(hoursOld + 2, 1.5);
            item.Post.BaseScore = (float)score;
        }

        await _db.SaveChangesAsync();
    }
    
    private async Task RecordSeenPostsAsync(int userId, IEnumerable<int> postIds)
    {
        var now = DateTime.UtcNow;

        foreach (var postId in postIds)
        {
            var existing = await _db.UserSeenPosts
                .FirstOrDefaultAsync(s => s.UserId == userId && s.PostId == postId);

            if (existing != null)
            {
                existing.SeenAt = now;
            }
            else
            {
                _db.UserSeenPosts.Add(new UserSeenPost
                {
                    UserId = userId,
                    PostId = postId,
                    SeenAt = now
                });
            }
        }

        await _db.SaveChangesAsync();
    }
    
    private static int? GetUserId(ClaimsPrincipal? user)
    {
        if (user is null)
            return null;

        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                      ?? user.FindFirst("sub")?.Value;

        return int.TryParse(idClaim, out var id) ? id : null;
    }
}