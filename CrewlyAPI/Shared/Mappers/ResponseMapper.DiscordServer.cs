using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.File;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static PostDiscordResponse? MapToResponse(this DcServer? d, IFileService fileService, List<ActiveStyleResponse>? styles = null)
    {
        if (d is null) return null;
        return new PostDiscordResponse
        {
            Id = d.Id, 
            DiscordGuildName = d.DiscordGuildName, 
            DiscordIcon = d.DiscordGuildIcon ?? "", 
            Styles = styles ?? []
        };
    }

    public static PostDiscordResponse? MapToResponse(this DcServer? d, IFileService fileService, DcServerDataResponse? data)
    {
        if (d is null) return null;
        
        var ratingsList = d.DcServerRatings?.ToList() ?? [];
        var avgRating = ratingsList.Count == 0 ? 0.0 : ratingsList.Average(r => r.Rating);
        
        return new PostDiscordResponse
        {
            Id = d.Id, 
            DiscordGuildName = data?.GuildName ?? d.DiscordGuildName,
            DiscordIcon = data?.GuildIcon ?? d.DiscordGuildIcon ?? "",
            Description = d.Description, 
            Data = data, 
            AvgRating = (float)avgRating, 
            TotalRating = ratingsList.Count
        };
    }

    public static DcServerDetailedResponse? MapToDetailedResponse(
        this DcServer? s, 
        IFileService fileService,
        DcServerDataResponse? data = null, 
        int? currentUserId = null, 
        List<ActiveStyleResponse>? styles = null, 
        List<Models.Post>? news = null,
        int? topRank = null,
        bool includeStyles = true)
    {
        if (s is null) return null;
        
        var ratingsList = s.DcServerRatings?.ToList() ?? [];
        var avgRating = ratingsList.Count == 0 ? 0.0 : ratingsList.Average(r => r.Rating);
        var ratingGiven = currentUserId != null 
            ? ratingsList.FirstOrDefault(r => r.UserId == currentUserId)?.Rating ?? 0 
            : 0;

        var ratingDistribution = new Dictionary<int, int>
        {
            { 5, ratingsList.Count(r => r.Rating == 5) },
            { 4, ratingsList.Count(r => r.Rating == 4) },
            { 3, ratingsList.Count(r => r.Rating == 3) },
            { 2, ratingsList.Count(r => r.Rating == 2) },
            { 1, ratingsList.Count(r => r.Rating == 1) }
        };

        return new DcServerDetailedResponse
        {
            Id = s.Id, DiscordInvite = s.DiscordInvite, Description = s.Description,
            Category = s.Category.Name, BannerUrl = ResolveImagePath(fileService, "/discord-server/banner", s.BannerUrl) ?? "/discord-server/banner/default.webp",
            CreatedAt = s.Date,
            Badges = s.DcServerBadges?.Select((b, index) => b.MapToResponse(fileService, index)).Where(b => b != null).Cast<DcServerBadgeResponse>().ToList() ?? [],
            DiscordData = data,
            Styles = includeStyles ? (styles ?? []) : null,
            TopRank = topRank,
            Rating = avgRating,
            RatingGiven = ratingGiven,
            RatingBreakdown = ratingDistribution,
            Ratings = ratingsList.Select(r => r.MapToResponse(fileService, currentUserId)).ToList(),
            Grid = s.DcServerGrid.MapToResponse() ?? new DcServerGrid().MapToResponse(),
            News = news?
                .Select(n => n.MapToDetailedResponse(fileService, currentUserId))
                .Where(n => n != null)
                .Cast<PostDetailResponse>()
                .ToList() ?? [],
        };
    }

    public static DcServerRatingResponse? MapToResponse(this DcServerRating? r, IFileService fileService, int? currentUserId = null)
    {
        if (r is null) return null;

        var isLiked = currentUserId.HasValue && (r.Likes?.Any(l => l.UserId == currentUserId.Value) ?? false);
        var likesCount = r.Likes?.Count ?? 0;

        return new DcServerRatingResponse
        {
            Id = r.Id,
            Username = r.User?.Username ?? "",
            AvatarUrl = fileService.GetValidFilePath($"/user/avatars/{r.User?.AvatarUrl}") ?? "",
            Rating = r.Rating,
            Text = r.Comment,
            Liked = isLiked,
            Likes = likesCount,
            Date = r.Date
        };
    }

    public static DcServerCommentResponse? MapToResponse(this DcServerComment? c, IFileService fileService, int? currentUserId = null)
    {
        if (c is null) return null;
        return new DcServerCommentResponse
        {
            Id = c.Id, UserId = c.UserId, Username = c.User?.Username ?? "Unknown",
            AvatarUrl = fileService.GetValidFilePath($"/user/avatars/{c.User?.AvatarUrl}"), Text = c.Text, Date = c.Date,
            Likes = c.DcServerCommentLikes?.Count ?? 0,
            Liked = currentUserId.HasValue && (c.DcServerCommentLikes?.Any(l => l.UserId == currentUserId.Value) ?? false)
        };
    }

    public static DcServerBadgeResponse? MapToResponse(this DcServerBadge? badge, IFileService fileService, int position)
    {
        if (badge?.Badge is null) return null;
        return new DcServerBadgeResponse
        {
            Id = badge.Badge.Id,
            Name = badge.Badge.Name,
            ImgPath = ResolveImagePath(fileService, "/discord-server/badges", badge.Badge.ImgPath),
            IsActive = badge.Visible,
            Position = position
        };
    }

    public static DcServerGridResponse? MapToResponse(this DcServerGrid? g)
    {
        if (g is null) return null;
        return new DcServerGridResponse
        {
            ServerInfoCard = g.ServerInfoCard, CommentsCard = g.CommentsCard, NewsCard = g.NewsCard,
            RatingCard = g.RatingCard, SendBlupCard = g.SendBlupCard
        };
    }

    public static DcServerCategoryResponse? MapToResponse(this DcServerCategory? c) 
        => c is null ? null : new DcServerCategoryResponse { Id = c.Id, Name = c.Name };
}