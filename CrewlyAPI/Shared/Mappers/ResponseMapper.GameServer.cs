using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Game;
using CrewlyAPI.Shared.Mappers.Responses.Gameserver;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.GameStatistics;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static PostServerResponse? MapToResponse(this Gameserver? g, IFileService fileService, List<ActiveStyleResponse>? styles = null)
    {
        if (g is null) return null;

        return new PostServerResponse
        {
            Id = g.Id, UserId = g.UserId, Name = g.Name, Motto = g.Motto ?? "",
            Description = g.Description, Ip = g.Ip, DiscordServerId = g.DiscordServerId,
            DiscordInvite = g.DiscordInvite ?? "",
            Logo = ResolveImagePath(fileService, "/game-server/logos", g.Logo),
            Banner = ResolveImagePath(fileService, "/game-server/banners", g.Banner),
            //Styles = styles ?? []
        };
    }
    
    public static GameServerResponse? MapToDetailedResponse(
        this Gameserver? g, 
        IFileService fileService,
        User? currentUser,
        DcServer? dcServer,
        DcServerDataResponse? data = null,
        GameStatisticsResult? statistics = null, 
        List<ActiveStyleResponse>? styles = null, 
        List<Models.Post>? news = null,
        List<GameServerBadgeResponse>? badges = null,
        int? topRank = null)
    {
        if (g is null) return null;

        var myRating = currentUser != null ? g.GameserverRatings?.FirstOrDefault(r => r.UserId == currentUser.Id) : null;
        var avgRating = g.GameserverRatings?.Count > 0 ? g.GameserverRatings.Average(r => r.Rating) : 0;

        return new GameServerResponse
        {
            Id = g.Id, Name = g.Name, Motto = g.Motto ?? "", Description = g.Description, Ip = g.Ip,
            Logo = ResolveImagePath(fileService, "/game-server/logos", g.Logo), Banner = ResolveImagePath(fileService, "/game-server/banners", g.Banner),
            DiscordInvite = g.DiscordInvite,
            DiscordServer = dcServer != null ? dcServer.MapToResponse(fileService, data) : null,
            Game = g.Game.Name,
            Rating = avgRating,
            RatingGiven = myRating?.Rating ?? 0,
            RatingCount = g.GameserverRatings?.Count ?? 0,
            RatingBreakdown = new Dictionary<int, int>
            {
                [5] = g.GameserverRatings?.Count(x => x.Rating == 5) ?? 0,
                [4] = g.GameserverRatings?.Count(x => x.Rating == 4) ?? 0,
                [3] = g.GameserverRatings?.Count(x => x.Rating == 3) ?? 0,
                [2] = g.GameserverRatings?.Count(x => x.Rating == 2) ?? 0,
                [1] = g.GameserverRatings?.Count(x => x.Rating == 1) ?? 0,
            },
            TopRank = topRank,
            News = news?
                .Select(n => n.MapToDetailedResponse(fileService, currentUser?.Id))
                .Where(n => n != null)
                .Cast<PostDetailResponse>()
                .ToList() ?? [],
            Badges = badges ?? [],
            Ratings = g.GameserverRatings?
                .OrderByDescending(rt => myRating != null && rt.Id == myRating.Id)
                .ThenByDescending(rt => rt.Date)
                .Select(rt => rt.MapToResponse(fileService, currentUser?.Id))
                .Where(r => r != null)
                .Cast<RatingResponse>()
                .ToList() ?? [],
            Verified = g.Authenticated,
            CreatedAt = g.CreatedAt,
            Statistics = statistics ?? GameStatisticsResult.Fail(),
            Links = g.GameserverButtons?.Select(b => b.MapToResponse()).Where(b => b != null).Cast<GameServerButtonResponse>().ToList() ?? [],
            Styles = styles ?? [],
            Gallery = g.GameserverGalleryImages?.OrderBy(i => i.Order).Select(i => i.MapToResponse(fileService)).Where(i => i != null).Cast<GameServerGalleryImageResponse>().ToList() ?? [],
            Grid = g.Grid?.MapToResponse() ?? new GameServerGridResponse(),
        };
    }

    public static CommentResponse? MapToResponse(this GameserverComment? c, IFileService fileService, int? currentUserId = null)
    {
        if (c is null) return null;
        return new CommentResponse
        {
            Id = c.Id, Username = c.User?.Username ?? "Unknown",
            AvatarUrl = fileService.GetValidFilePath($"/user/avatars/{c.User?.AvatarUrl}"), Text = c.Text, Date = c.Date,
            Likes = c.GameserverCommentLikes?.Count ?? 0,
            Liked = currentUserId.HasValue && (c.GameserverCommentLikes?.Any(l => l.UserId == currentUserId.Value) ?? false)
        };
    }

    public static RatingResponse? MapToResponse(this GameserverRating? r, IFileService fileService, int? currentUserId)
    {
        if (r is null) return null;
        return new RatingResponse
        {
            Id = r.Id, Username = r.User?.Username ?? "Unknown",
            AvatarUrl = fileService.GetValidFilePath($"/user/avatars/{r.User?.AvatarUrl}"), Rating = r.Rating,
            Text = r.Comment, Date = r.Date,
            LikesCount = r.Likes.Count,
            Liked = currentUserId.HasValue && r.Likes.Any(l => l.UserId == currentUserId.Value)
        };
    }
    
    public static GameServerButtonResponse? MapToResponse(this GameserverButton? button)
    {
        if (button is null) return null;
        return new GameServerButtonResponse { Id = button.Id, Text = button.Text, Url = button.Url };
    }

    public static GameServerBadgeResponse? MapToResponse(this GameserverBadgeAward? award, IFileService fileService)
    {
        if (award?.Badge is null) return null;
        return new GameServerBadgeResponse
        {
            Id = award.Badge.Id,
            Key = award.Badge.Key,
            ImgPath = fileService.GetValidFilePath($"/game-server/badges/{award.Badge.ImgPath}"),
            IsActive = award.IsActive,
            Position = award.Position,
            AwardedAt = award.AwardedAt
        };
    }

    public static GameServerGalleryImageResponse? MapToResponse(this GameserverGalleryImage? img, IFileService fileService)
    {
        if (img is null) return null;
        return new GameServerGalleryImageResponse {
            Id = img.Id,
            Path = fileService.GetValidFilePath($"/game-server/gallery/{img.Path}"),
            Order = img.Order
        };
    }

    public static GameServerGridResponse? MapToResponse(this GameserverGrid? g)
    {
        if (g is null) return null;
        return new GameServerGridResponse
        {
            ServerStatus = g.ServerStatusPosition, AboutServer = g.AboutServerPosition,
            News = g.NewsPosition, Gallery = g.GalleryPosition,
            SendBlupsPanel = g.SendBlupsPanelPosition, Links = g.LinksPosition
        };
    }

    public static GameResponse? MapToResponse(this Game? g)
    {
        if (g is null) return null;
        return new GameResponse { Id = g.Id, Name = g.Name, SupportServer = g.SupportServer == 1 };
    }
}