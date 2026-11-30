using System.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using CrewlyAPI.Modules.Ad.Storage;
using CrewlyAPI.Shared.Mappers.Responses;
using static CrewlyAPI.Shared.Mappers.ResponseMapper;

namespace CrewlyAPI.Modules.Ad;

public class AdService : IAdService
{
    private readonly AppDbContext _db;
    private readonly IFileService _fileService;
    private readonly RewardSessionStore _rewardSessionStore;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public AdService(AppDbContext db, IFileService fileService, RewardSessionStore rewardSessionStore)
    {
        _db = db;
        _fileService = fileService;
        _rewardSessionStore = rewardSessionStore;
    }

    private static readonly Dictionary<int, int> TierWeights = new()
    {
        [1] = 100,
        [2] = 50,
        [3] = 20
    };

    private const int DefaultTierWeight = 1;

    private const int MaxDailyViews = 4;
    private static readonly TimeSpan Cooldown = TimeSpan.FromHours(1);

    public async Task<AdResponse?> StartRewardAsync(ClaimsPrincipal user)
    {
        var userId = GetUserId(user);

        if (_rewardSessionStore.TryGet(userId, out _))
            throw new DuplicateNameException(_messages.Error.AD_VIEWING_IS_ALREADY_UNDERWAY);

        var (allowed, error) = await CheckRewardEligibilityAsync(userId);
        if (!allowed)
            throw new InvalidOperationException(error);

        var ad = await GetAdAsync();
        if (ad is null)
            throw new KeyNotFoundException(_messages.Error.NO_AVAILABLE_AD);

        var session = new RewardSession
        {
            UserId = userId,
            AdId = ad.Id,
            StartedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddSeconds(ad.ViewTime)
        };

        if (!_rewardSessionStore.TryStart(session))
            throw new DuplicateNameException(_messages.Error.AD_VIEWING_IS_ALREADY_UNDERWAY);

        return ad.MapToResponse(_fileService);
    }

    public async Task<float> VerifyRewardAsync(ClaimsPrincipal user)
    {
        var userId = GetUserId(user);

        if (!_rewardSessionStore.TryValidate(userId, out var session))
            throw new InvalidOperationException(_messages.Error.AD_VIEWING_NOT_FINISHED_OR_NOT_FOUND);

        var dbUser = await _db.Users.FindAsync(userId);
        if (dbUser is null)
            throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);
        
        dbUser.Blups += 0.5f;

        _db.AdRewardViews.Add(new AdRewardView
        {
            UserId = session!.UserId,
            AdId = session.AdId,
            Date = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return 0.5f;
    }

    public async Task<Models.Ad?> GetAdAsync()
    {
        var activeAds = await GetActiveAdsAsync();
        if (activeAds.Count == 0)
            return null;

        var adIds = activeAds.Select(a => a.Id).ToList();
        var latestStatistics = await _db.AdStatistics
            .Where(s => adIds.Contains(s.AdId))
            .GroupBy(s => s.AdId)
            .Select(g => g.OrderByDescending(s => s.Date).FirstOrDefault())
            .ToDictionaryAsync(s => s!.AdId);
        
        var weightedAds = new List<(Models.Ad Ad, double Weight)>(activeAds.Count);

        foreach (var ad in activeAds)
        {
            latestStatistics.TryGetValue(ad.Id, out var latestStatistic);
            weightedAds.Add((ad, CalculateWeight(ad, latestStatistic)));
        }
        
        return PickWeightedRandom(weightedAds);
    }

    private static int GetUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? user.FindFirst("sub")?.Value;

        return int.Parse(idClaim!);
    }

    private async Task<(bool Allowed, string? ErrorMessage)> CheckRewardEligibilityAsync(int userId)
    {
        var todayViews = await _db.AdRewardViews
            .Where(v => v.UserId == userId && v.Date >= DateTime.UtcNow.Date)
            .OrderByDescending(v => v.Date)
            .ToListAsync();
        
        if (todayViews.Count >= MaxDailyViews)
            return (false, _messages.Error.AD_DAILY_LIMIT_REACHED);
        
        var lastView = todayViews.FirstOrDefault();
        if (lastView is not null && DateTime.UtcNow - lastView.Date < Cooldown)
            return (false, _messages.Error.AD_COOLDOWN_ACTIVE);
        
        return (true, null);
    }

    private async Task<List<Models.Ad>> GetActiveAdsAsync()
    {
        var ads = await _db.Ads
            .Where(ad => ad.AvailableTo > DateTime.UtcNow)
            .Include(ad => ad.Advertiser)
            .ToListAsync();
        
        return ads
            .Where(ad => _fileService.Exists(ad.ImgPath))
            .ToList();
    }

    private static Models.Ad PickWeightedRandom(List<(Models.Ad Ad, double Weight)> weightedAds)
    {
        var totalWeight = weightedAds.Sum(x => x.Weight);

        var roll = Random.Shared.NextDouble() * totalWeight;

        double cumulative = 0;
        foreach (var (ad, weight) in weightedAds)
        {
            cumulative += weight;

            if (roll <= cumulative)
                return ad;
        }

        return weightedAds[^1].Ad;
    }

    private static double CalculateWeight(Models.Ad ad, AdStatistic? statistic)
    {
        var views = statistic?.Views ?? 0;
        return GetTierWeight(ad.Tier) / (views + 1.0);
    }

    private static int GetTierWeight(int tier)
    {
        return TierWeights.GetValueOrDefault(tier, DefaultTierWeight);
    }
}