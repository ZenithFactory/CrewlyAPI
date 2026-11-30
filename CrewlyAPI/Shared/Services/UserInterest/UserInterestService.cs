using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;

namespace CrewlyAPI.Shared.Services.UserInterest;

public class UserInterestService : IUserInterestService
{
    private readonly AppDbContext _db;

    public UserInterestService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task HandleLikeInteractionAsync(int userId, int postId, bool isLiked)
    {
        var post = await _db.Posts
            .AsNoTracking()
            .Include(p => p.PostTags)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post is null || !post.PostTags.Any()) return;

        var tagIds = post.PostTags.Select(pt => pt.TagId).Distinct().ToList();

        var existingInteractions = await _db.UserTagInteractions
            .Where(i => i.UserId == userId && tagIds.Contains(i.TagId))
            .ToDictionaryAsync(i => i.TagId);

        foreach (var tagId in tagIds)
        {
            if (existingInteractions.TryGetValue(tagId, out var interaction))
            {
                interaction.Weight = Math.Max(0, interaction.Weight + (isLiked ? 1 : -1));
                interaction.LastInteractedAt = DateTime.UtcNow;
            } else if (isLiked)
            {
                _db.UserTagInteractions.Add(new UserTagInteraction
                {
                    UserId = userId,
                    TagId = tagId,
                    Weight = 1,
                    LastInteractedAt = DateTime.UtcNow
                });
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task HandlePostCreatedAsync(int userId, List<int> tagIds)
    {
        if (tagIds.Count == 0) return;

        var distinctTagIds = tagIds.Distinct().ToList();
        
        var existingInteractions = await _db.UserTagInteractions
            .Where(i => i.UserId == userId && distinctTagIds.Contains(i.TagId))
            .ToDictionaryAsync(i => i.TagId);
        
        foreach (var tagId in distinctTagIds)
        {
            if (existingInteractions.TryGetValue(tagId, out var interaction))
            {
                interaction.Weight += 5;
                interaction.LastInteractedAt = DateTime.UtcNow;
            } else
            {
                _db.UserTagInteractions.Add(new UserTagInteraction
                {
                    UserId = userId,
                    TagId = tagId,
                    Weight = 5,
                    LastInteractedAt = DateTime.UtcNow
                });
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task SyncFavouriteGamesAsync(int userId, List<int> currentFavTagIds, List<int> newFavTagIds)
    {
        var addedTagIds = newFavTagIds.Except(currentFavTagIds).ToList();
        var removedTagIds = currentFavTagIds.Except(newFavTagIds).ToList();

        if (!addedTagIds.Any() && !removedTagIds.Any()) return;

        var allAffectedTagIds = addedTagIds.Concat(removedTagIds).Distinct().ToList();

        var existingInteractions = await _db.UserTagInteractions
            .Where(i => i.UserId == userId && allAffectedTagIds.Contains(i.TagId))
            .ToDictionaryAsync(i => i.TagId);
        
        foreach (var tagId in addedTagIds)
        {
            if (existingInteractions.TryGetValue(tagId, out var interaction))
            {
                interaction.Weight += 10;
                interaction.LastInteractedAt = DateTime.UtcNow;
            }
            else
            {
                _db.UserTagInteractions.Add(new UserTagInteraction
                {
                    UserId = userId,
                    TagId = tagId,
                    Weight = 10,
                    LastInteractedAt = DateTime.UtcNow
                });
            }
        }
        
        foreach (var tagId in removedTagIds)
        {
            if (existingInteractions.TryGetValue(tagId, out var interaction))
            {
                interaction.Weight = Math.Max(0, interaction.Weight - 10);
                interaction.LastInteractedAt = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task ParseAndSyncDescriptionAsync(int userId, string description)
    {
        throw new NotImplementedException();
    }

    public async Task<Dictionary<int, float>> GetUserTagWeightsAsync(int userId)
    {
        return await _db.UserTagInteractions
            .AsNoTracking()
            .Where(i => i.UserId == userId && i.Weight > 0)
            .ToDictionaryAsync(i => i.TagId, i => i.Weight);
    }

    public async Task<float> GetUserTotalWeightAsync(int userId)
    {
        return await _db.UserTagInteractions
            .AsNoTracking()
            .Where(i => i.UserId == userId && i.Weight > 0)
            .SumAsync(i => i.Weight);
    }
}