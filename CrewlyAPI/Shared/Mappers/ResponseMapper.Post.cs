using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Feed;
using CrewlyAPI.Shared.Mappers.Responses.Game;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Services.File;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static PostDetailResponse? MapToDetailedResponse(
        this Post? p,
        IFileService fileService,
        int? currentUserId = null,
        DcServerDataResponse? discordData = null)
    {
        if (p is null) return null;

        return new PostDetailResponse
        {
            Id = p.Id,
            Text = p.Body.Trim(),
            Type = p.Type,
            Date = p.Date,
            Views = p.Views,
            ShowDiscord = !p.HideDiscord,
            DiscordName = !p.HideDiscord ? p.User.Discord : null,
            Title = p.Title?.Trim(),
            Attachment = !string.IsNullOrEmpty(p.Attachment)
                ? fileService.GetValidFilePath($"/post/attachments/{p.Attachment}")
                : null,
            Likes = p.PostLikes?.Count ?? 0,
            Liked = currentUserId.HasValue && (p.PostLikes?.Any(l => l.UserId == currentUserId.Value) ?? false),
            Shares = p.PostShares?.Count ?? 0,
            CommentCount = p.PostComments.Count,
            Game = p.Game.MapToResponse() ?? new GameResponse(),
            Tags = p.PostTags?
                .Where(pt => pt.Tag != null)
                .Select(pt => pt.Tag.MapToResponse())
                .ToList() ?? [],
            User = p.User.MapToCompactResponse(fileService)!,
            Server = p.Server?.MapToResponse(fileService),
            DiscordServer = p.DiscordServer?.MapToResponse(fileService, discordData)
        };
    }

    public static CommentResponse? MapToResponse(this PostComment? c, IFileService fileService, int? currentUserId = null, int? commentCount = null)
    {
        if (c is null) return null;

        return new CommentResponse
        {
            Id = c.Id,
            Username = c.User?.Username ?? "Unknown",
            AvatarUrl = fileService.GetValidFilePath($"/user/avatars/{c.User?.AvatarUrl}"),
            Text = c.Text.Trim(),
            Date = c.Date,
            ParentCommentId = c.ParentCommentId,
            Likes = c.PostCommentLikes?.Count ?? 0,
            Liked = currentUserId.HasValue && (c.PostCommentLikes?.Any(cl => cl.UserId == currentUserId.Value) ?? false),
            CommentCount = commentCount ?? 0
        };
    }
    
    public static FeedItemResponse MapToFeed(this PostDetailResponse post) => new() { Type = FeedItemType.Post, Post = post };
    public static FeedItemResponse MapToFeed(this AdResponse ad) => new() { Type = FeedItemType.Ad, Ad = ad };
}