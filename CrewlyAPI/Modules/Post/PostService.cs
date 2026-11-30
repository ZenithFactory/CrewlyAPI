using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.Ad;
using CrewlyAPI.Modules.DiscordServer;
using CrewlyAPI.Modules.GameServer;
using CrewlyAPI.Modules.Post.Requests;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Mappers.Responses.Feed;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Services.Feed;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using static CrewlyAPI.Shared.Mappers.ResponseMapper;
using System.Text.RegularExpressions;

namespace CrewlyAPI.Modules.Post;

public partial class PostService : IPostService
{
    #region Fields & Constructor

    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();
    private readonly IFileService _fileService;
    private readonly IAdService _adService;
    private readonly INotificationInternalService _notificationInternal;
    private readonly IFeedService _feedService;
    private readonly IDiscordServerService _discordServerService;

    public PostService(
        AppDbContext db, 
        TokenService tokenService, 
        IFileService fileService, 
        IAdService adService, 
        INotificationInternalService notificationInternal,
        IFeedService feedService,
        IDiscordServerService discordServerService)
    {
        _db = db;
        _tokenService = tokenService;
        _fileService = fileService;
        _adService = adService;
        _notificationInternal = notificationInternal;
        _feedService = feedService;
        _discordServerService = discordServerService;
    }

    #endregion

    #region Server CRUD Operations

    public async Task<PagedFeedItemResponse> GetPostsAsync(int page, string type, string? tags, int? gameId, string? search, string? username, ClaimsPrincipal user)
    {
        return await _feedService.GetFeedAsync(page, type, tags, gameId, search, username, user);
    }

    public async Task<PostDetailResponse> GetPostByIdAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetUserId(user);
        
        if (id <= 0) throw new BadHttpRequestException(_messages.Error.INVALID_CREDENTIALS); // => validate post id

        var post = await _db.Posts // => get post from db
            .Where(p => p.Id == id && !p.Deleted && !p.Suspended)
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
            .Include(p => p.PostLikes)
            .FirstOrDefaultAsync();
        
        if (post == null) throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND); // => if post is null return POST_NOT_FOUND
        
        post.Views++;
        await _db.SaveChangesAsync();

        var discordData = post.DiscordServer != null
            ? await _discordServerService.GetDiscordServerDataAsync(post.DiscordServer.DiscordInvite)
            : null;
        return post.MapToDetailedResponse(_fileService, userId, discordData)!;
    }

    public async Task<PostDetailResponse> CreatePostAsync(CreatePostRequest dto, IFormFile? file, ClaimsPrincipal user) // => create post
    {
        var userId = GetRequiredUserId(user); // => get user from token

        if (dto.GameId.HasValue) // => game data
        {
            var gameExists = await _db.Games.AnyAsync(g => g.Id == dto.GameId.Value);
            if (!gameExists) throw new KeyNotFoundException(_messages.Error.GAME_NOT_FOUND);
        }

        int? serverId = null;
        if (dto.PostType == PostType.server_post_news || dto.PostType == PostType.server_post_update)
        {
            if (dto.ServerId.HasValue) // => server data
            {
                var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == dto.ServerId.Value);
                if (gameServer is null) throw new KeyNotFoundException(_messages.Error.GAME_SERVER_NOT_FOUND);

                if (!await GameServerService.CheckAccessAsync(gameServer, userId, _db, false))
                    throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
                
                serverId = gameServer.Id;
            }
        }

        int? discordId = null;
        if (dto.PostType == PostType.discord_server_news)
        {
            var discordServer = await _db.DcServers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (discordServer is null)
                throw new KeyNotFoundException(_messages.Error.DC_SERVER_NOT_FOUND);

            discordId = discordServer.Id;
        }

        string? attachmentPath = null;
        if (file != null)
        {
            try
            {
                var path = await _fileService.UploadFileAsync(file, "post/attachments");
                attachmentPath = Path.GetFileName(path);
            }
            catch
            {
                throw new InvalidOperationException(_messages.Error.INVALID_FILE_FORMAT);
            }
        }

        var post = new Models.Post // => create new post
        {
            UserId = userId,
            Type = dto.PostType.ToString().Replace("_", "-"),
            Title = NormalizeSingleLine(dto.Title?.Trim()),
            Body = NormalizeMultiLine(dto.Text.Trim()),
            Attachment = attachmentPath,
            GameId = dto.GameId,
            ServerId = serverId,
            DiscordId = discordId,
            HideDiscord = dto.PostType == PostType.team_mate_finder ? false : !dto.ShowDiscord,
            Highlighted = dto.Highlighted,
            Date = DateTime.UtcNow
        };

        if (dto.PostTagIds != null)
        {
            var tags = await _db.Tags
                .Where(x => dto.PostTagIds.Contains(x.Id))
                .ToListAsync();
                
            foreach (var tag in tags)
            {
                post.PostTags.Add(new PostTag
                {
                    TagId = tag.Id
                });

                tag.UsageCount++;
            }
        }

        _db.Posts.Add(post); // => add column to table
        await _db.SaveChangesAsync(); // => save changes to db

        var savedPost = await _db.Posts
            .Include(p => p.User)
            .Include(p => p.Server)
            .Include(p => p.Game)
            .Include(p => p.DiscordServer)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
            .Include(p => p.PostComments)
            .FirstOrDefaultAsync(p => p.Id == post.Id);

        var discordData = savedPost.DiscordServer != null
            ? await _discordServerService.GetDiscordServerDataAsync(savedPost.DiscordServer.DiscordInvite)
            : null;
        return savedPost.MapToDetailedResponse(_fileService, userId, discordData)!; // => return new post
    }

    public async Task<bool> LikePostAsync(int id, ClaimsPrincipal user) // => toggles a like on a post for the current user
    {
        var userId = GetRequiredUserId(user); // => get current user from token

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post == null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND); // => return 404 if post not found
        
        var existingLike = await _db.PostLikes // => check if the user already liked this post
            .FirstOrDefaultAsync(l => l.PostId == id && l.UserId == userId);
        
        bool isLikedNow;

        if (existingLike == null) // => like the post if not already liked
        {
            var newLike = new PostLike
            {
                PostId = id,
                UserId = userId,
                Date = DateTime.UtcNow
            };

            _db.PostLikes.Add(newLike);
            isLikedNow = true;

            if (post.UserId != userId)
            {
                var actor = await _db.Users.FindAsync(userId);
                var actorName = actor?.Username ?? "Unknown";

                await _notificationInternal.SendNotificationAsync(
                    targetUserId: post.UserId,
                    type: NotificationType.LikeOnPost,
                    title: "Új kedvelés",
                    body: $"{actorName} kedvelte a posztodat.",
                    data: new LikeOnPostData
                    {
                        Path = $"/post/{post.Id}",
                        PostId = post.Id.ToString(),
                        ActorUsername = actorName
                    }
                );
            }
        }
        else // => unlike the post if already liked
        {
            _db.PostLikes.Remove(existingLike);
            isLikedNow = false;
        }

        await _db.SaveChangesAsync(); // => persist changes

        return isLikedNow;
    }

    public async Task SharePostAsync(int id, ClaimsPrincipal user) // => shares a post for the current user (only once per user)
    {
        if (user is null)
            return;

        var userId = GetUserId(user); // => get current user from token
        if (!userId.HasValue)
            return;

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post == null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND); // => return 404 if post not found
        
        var existingShare = await _db.PostShares // => check if the user already shared this post
            .FirstOrDefaultAsync(l => l.PostId == id && l.UserId == userId.Value);

        if (existingShare != null)
            return;
        
        var newShare = new PostShare
        {
            PostId = id,
            UserId = userId.Value,
            Date = DateTime.UtcNow
        };

        _db.PostShares.Add(newShare);
        await _db.SaveChangesAsync(); // => persist changes
    }

    public async Task<PostDetailResponse> UpdatePostAsync(UpdatePostRequest dto, IFormFile? file, int id, ClaimsPrincipal user) // => updates the body of an existing post (only the post owner can update)
    {
        var userId = GetUserId(user); // => get current user from token
        if (!userId.HasValue)
            throw new UnauthorizedAccessException();
        
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post == null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND); // => return 404 if post not found

        if (post.Type == "server-post-news" || post.Type == "server-post-update")
        {
            if (!post.ServerId.HasValue)
                throw new ForbiddenException(_messages.Error.NOT_YOURS);
                
            var gameServer = await _db.Gameservers.FirstOrDefaultAsync(g => g.Id == post.ServerId.Value);

            if (gameServer == null || !await GameServerService.CheckAccessAsync(gameServer, userId.Value, _db, justOwner: false))
            {
                throw new ForbiddenException(_messages.Error.NOT_YOURS);
            }
        }
        else
        {
            if (post.UserId != userId) // => only the owner can update the post
                throw new ForbiddenException(_messages.Error.NOT_YOURS);
        }
        
        if (dto.Title != null)
            post.Title = NormalizeSingleLine(dto.Title);

        post.Body = NormalizeMultiLine(dto.Text);

        if (file != null)
        {
            try
            {
                var newPath = await _fileService.ReplaceFileAsync(file, "post/attachments", post.Attachment);
                post.Attachment = Path.GetFileName(newPath);
            }
            catch
            {
                throw new InvalidOperationException(_messages.Error.INVALID_FILE_FORMAT);
            }
        }

        await _db.SaveChangesAsync(); // => persist changes

        var updatedPost = await PostService.FetchPostsAsync(_db.Posts)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (updatedPost is null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND);
        
        var discordData = updatedPost.DiscordServer != null
            ? await _discordServerService.GetDiscordServerDataAsync(updatedPost.DiscordServer.DiscordInvite)
            : null;
        var mappedResponse = updatedPost.MapToDetailedResponse(_fileService, userId, discordData);

        return mappedResponse!;
    }

    public async Task<bool> FollowPostAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post is null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND);

        var existingFollow = await _db.PostFollows
            .FirstOrDefaultAsync(f => f.PostId == id && f.UserId == userId);
        
        bool isFollowedNow;

        if (existingFollow is null)
        {
            _db.PostFollows.Add(new PostFollow
            {
                PostId = id,
                UserId = userId,
                Date = DateTime.UtcNow
            });
            isFollowedNow = true;
        }
        else
        {
            _db.PostFollows.Remove(existingFollow);
            isFollowedNow = false;
        }

        await _db.SaveChangesAsync();
        return isFollowedNow;
    }

    public async Task DeletePostAsync(int id, ClaimsPrincipal user) // => soft-deletes a post (owner or moderator only)
    {
        var userId = GetUserId(user); // => get current user from token

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post == null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND);

        var isModerator = user.HasClaim("moderator", "1");

        if (post.UserId != userId && !isModerator) // => only owner or moderator can delete
            throw new ForbiddenException(_messages.Error.NOT_YOURS);
        
        post.Deleted = true; // => soft delete - mark as deleted instead of removing from db

        if (isModerator && post.UserId != userId)
        {
            await _notificationInternal.SendNotificationAsync(
            targetUserId: post.UserId,
            type: NotificationType.System,
            title: "Posztod fel lett függesztve",
            body: $"A(z) '{post.Title ?? "cím nélküli"}' című posztodat egy moderátor eltávolította / felfüggesztette.",
            data: new LikeOnPostData
            {
                PostId = post.Id.ToString(),
                ActorUsername = "System"
            }
        );
        }

        await _db.SaveChangesAsync(); // => persist changes
    }

    #endregion

    #region Comment CRUD Operations

    public async Task<PagedCommentsResponse> GetPostCommentsAsync(int id, ClaimsPrincipal user, int? page, int? parentCommentId)
    {
        var userId = GetUserId(user);
        
        var existsPost = await _db.Posts.AnyAsync(p => p.Id == id); // => check if post exists
        if (!existsPost) throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND);

        var pageNumber = page ?? 1;
        const int pageSize = 10;
        
        var comments = await _db.PostComments // => fetch comments with user and likes
            .AsNoTracking()
            .Where(c => c.PostId == id && !c.Deleted && c.ParentCommentId == parentCommentId)
            .Include(c => c.User)
            .Include(c => c.PostCommentLikes)
            .OrderByDescending(c => c.Date)
            .Skip((pageNumber - 1) * 10)//
            .Take(pageSize + 1)
            .ToListAsync();
        
        var hasMore = comments.Count > pageSize;   
        if (hasMore)
            comments = comments.Take(pageSize).ToList(); 
    
        if (comments.Count <= 0) 
            return new PagedCommentsResponse { Comments = [], HasMore = false };

        var allCommentNodes = await _db.PostComments
            .AsNoTracking()
            .Where(c => c.PostId == id && !c.Deleted && c.ParentCommentId != null)
            .Select(c => new { c.Id, ParentId = c.ParentCommentId!.Value })
            .ToListAsync();

        var childLookup = allCommentNodes.ToLookup(x => x.ParentId, x => x.Id);

        int CountAllDescendants(int commentId)
        {
            var count = 0;
            if (childLookup.Contains(commentId))
            {
                foreach (var childId in childLookup[commentId])
                {
                    count += 1 + CountAllDescendants(childId);
                }
            }

            return count;
        }

        var response = comments
            .Select(c => c.MapToResponse(_fileService, userId, CountAllDescendants(c.Id)))
            .ToList();

        return new PagedCommentsResponse { Comments = response!, HasMore = hasMore };
    }

    public async Task<CommentResponse> CreatePostCommentAsync(CreatePostCommentRequest dto, int id, ClaimsPrincipal user) // => Creates a new comment on a post
    {
        var userId = GetRequiredUserId(user); // => get current user from token
        
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.Deleted);
        if (post == null)
            throw new KeyNotFoundException(_messages.Error.POST_NOT_FOUND); // => return 404 if post not found
        
        var newPostComment = new PostComment // => build new comment entity
        {
            UserId = userId,
            PostId = post.Id,
            Text = NormalizeMultiLine(dto.Text.Trim()),
            Deleted = false,
            Date = DateTime.UtcNow,
            ParentCommentId = dto.ParentCommentId ?? null // => support nested comments
        };

        _db.PostComments.Add(newPostComment);
        await _db.SaveChangesAsync(); // => persist changes

        var dbUser = await _db.Users.FindAsync(userId);
        newPostComment.User = dbUser!;

        var followerUserIds = await _db.PostFollows
            .Where(f => f.PostId == post.Id && f.UserId != userId && f.UserId != post.UserId)
            .Select(f => f.UserId)
            .ToListAsync();

        // send notification
        var actorName = dbUser?.Username ?? "Unknown";

        foreach (var followerId in followerUserIds)
        {
            await _notificationInternal.SendNotificationAsync(
                targetUserId: followerId,
                type: NotificationType.CommentOnPost,
                title: "Új hozzászólás egy követett posztnál",
                body: $"{actorName} hozzászólt egy általad követett poszthoz.",
                data: new CommentOnPostData
                {
                    Path = $"/post/{post.Id}",
                    PostId = post.Id.ToString(),
                    CommentId = newPostComment.Id.ToString(),
                    ActorUsername = actorName
                }
            );
        }


        if (dto.ParentCommentId.HasValue)
        {
            var parentComment = await _db.PostComments
                .FirstOrDefaultAsync(c => c.Id == dto.ParentCommentId.Value);
            
            if (parentComment != null && parentComment.UserId != userId)
            {
                await _notificationInternal.SendNotificationAsync(
                    targetUserId: parentComment.UserId,
                    type: NotificationType.CommentOnComment,
                    title: "Új válasz a kommentedre",
                    body: $"{actorName} válaszolt a kommentedre.",
                    data: new CommentOnCommentData
                    {
                        Path = $"/post/{post.Id}",
                        PostId = post.Id.ToString(),
                        CommentId = newPostComment.Id.ToString(),
                        ActorUsername = actorName
                    }
                );
            }

            if (post.UserId != userId && (parentComment == null || post.UserId != parentComment.UserId))
            {
                await _notificationInternal.SendNotificationAsync(
                    targetUserId: post.UserId,
                    type: NotificationType.CommentOnPost,
                    title: "Új hozzászólás",
                    body: $"{actorName} hozzászólt a posztodhoz.",
                    data: new CommentOnPostData
                    {
                        Path = $"/post/{post.Id}",
                        PostId = post.Id.ToString(),
                        CommentId = newPostComment.Id.ToString(),
                        ActorUsername = actorName
                    }
                );
            }
        }
        else
        {
            if (post.UserId != userId)
            {
                await _notificationInternal.SendNotificationAsync(
                    targetUserId: post.UserId,
                    type: NotificationType.CommentOnPost,
                    title: "Új hozzászólás",
                    body: $"{actorName} hozzászólt a posztodhoz.",
                    data: new CommentOnPostData
                    {
                        Path = $"/post/{post.Id}",
                        PostId = post.Id.ToString(),
                        CommentId = newPostComment.Id.ToString(),
                        ActorUsername = actorName
                    }
                );
            }
        }

        return newPostComment.MapToResponse(_fileService, userId)!;
    }

    public async Task<bool> LikePostCommentAsync(int postId, int commentId, ClaimsPrincipal user) // => toggles a like on a comment for the current user
    {
        var userId = GetRequiredUserId(user); // => get current user from token
        
        var comment = await _db.PostComments // => find comment by id and post id
            .FirstOrDefaultAsync(c => c.Id == commentId && c.PostId == postId && !c.Deleted);
        
        if (comment == null)
            throw new KeyNotFoundException(_messages.Error.COMMENT_NOT_FOUND); // => return 404 if comment not found
        
        var existingCommentLike = await _db.PostCommentLikes // => check if the user already liked this comment
            .FirstOrDefaultAsync(cl => cl.CommentId == commentId && cl.UserId == userId);
        
        bool isLikedNow;

        if (existingCommentLike == null) // => like the comment if not already liked
        {
            var newCommentLike = new PostCommentLike
            {
                CommentId = commentId,
                UserId = userId,
                Date = DateTime.UtcNow
            };

            _db.PostCommentLikes.Add(newCommentLike);
            isLikedNow = true;

            if (comment.UserId != userId)
            {
                var actor = await _db.Users.FindAsync(userId);
                var actorName = actor?.Username ?? "Unknown";

                await _notificationInternal.SendNotificationAsync(
                    targetUserId: comment.UserId,
                    type: NotificationType.LikeOnComment,
                    title: "Új kedvelés a kommentedre",
                    body: $"{actorName} kedvelte a kommentedet.",
                    data: new LikeOnCommentData
                    {
                        Path = $"/post/{postId}",
                        PostId = postId.ToString(),
                        CommentId = commentId.ToString(),
                        ActorUsername = actorName
                    }
                );
            }
        }
        else // => unlike the comment if already liked
        {
            _db.PostCommentLikes.Remove(existingCommentLike);
            isLikedNow = false;
        }

        await _db.SaveChangesAsync(); // => persist changes

        return isLikedNow;
    }

    public async Task<PostComment> UpdatePostCommentAsync(UpdatePostCommentRequest dto, int postId, int commentId, ClaimsPrincipal user) // => updates the text of an existing comment (only the comment owner can update)
    {
        var userId = GetUserId(user); // => get current user from token
        
        var comment = await _db.PostComments.FirstOrDefaultAsync(c => c.PostId == postId && c.Id == commentId && !c.Deleted);
        if (comment == null)
            throw new KeyNotFoundException(_messages.Error.COMMENT_NOT_FOUND); // => return 404 if comment not found
        
        if (comment.UserId != userId) // => only the owner can update the comment
            throw new ForbiddenException(_messages.Error.NOT_YOURS);
        
        comment.Text = NormalizeMultiLine(dto.Text);

        await _db.SaveChangesAsync(); // => persist changes

        return comment;
    }

    public async Task DeletePostCommentAsync(int postId, int commentId, ClaimsPrincipal user) // => soft-deletes a comment (owner or moderator only)
    {
        var userId = GetUserId(user); // => get current user from token

        var allPostComments = await _db.PostComments
            .Where(c => c.PostId == postId && !c.Deleted)
            .ToListAsync();
        
        var postComment = allPostComments.FirstOrDefault(c => c.Id == commentId);
        if (postComment == null)
            throw new KeyNotFoundException(_messages.Error.COMMENT_NOT_FOUND); // => return 404 if comment not found
        
        var isModerator = user.HasClaim("moderator", "1");
        
        if (postComment.UserId != userId && !isModerator) // => only owner or moderator can delete
            throw new ForbiddenException(_messages.Error.NOT_YOURS);

        SoftDeleteCommentAndReplies(postComment, allPostComments);
        
        await _db.SaveChangesAsync(); // => persist changes
    }

    #endregion

    #region Other Methods
    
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

    private void SoftDeleteCommentAndReplies(PostComment targetComment, List<PostComment> allComments)
    {
        targetComment.Deleted = true;

        var directReplies = allComments.Where(c => c.ParentCommentId == targetComment.Id).ToList();

        foreach (var reply in directReplies)
        {
            // RECURSIVE
            SoftDeleteCommentAndReplies(reply, allComments);
        }
    }
    
    public static IQueryable<Models.Post> FetchPostsAsync(IQueryable<Models.Post> query, string? username = null, int? serverId = null) // => shared helper: builds the base post query with all necessary includes applied
    {
        query = query.Include(p => p.User);

        if (username != null)
            query = query.Where(p => p.User.Username == username);
        
        if (serverId != null)
            query = query.Where(p => p.ServerId == serverId);

        return query
            .Where(p => !p.Deleted && !p.Suspended) // => exclude deleted and suspended posts
            .Where(p => !(p.Type == "server" && p.ServerId == null) &&
                        !(p.Type == "server-news" && p.ServerId == null) &&
                        !(p.Type == "discord" && p.DiscordId == null) &&
                        !(p.Type == "discord-server-news" && p.DiscordId == null))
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
            .Include(p => p.PostLikes)
            .OrderByDescending(p => p.Date); // => newest posts first
    }
    
    [GeneratedRegex(@"\s+")]
    private static partial Regex SingleLineWhitespaceRegex();

    [GeneratedRegex(@"[ \t]+")]
    private static partial Regex MultiLineWhitespaceRegex();

    private static string NormalizeSingleLine(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        return SingleLineWhitespaceRegex().Replace(text.Trim(), " ");
    }

    private static string NormalizeMultiLine(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        return MultiLineWhitespaceRegex().Replace(text.Trim(), " ");
    }
    #endregion
}