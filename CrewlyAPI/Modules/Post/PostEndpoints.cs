using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Modules.Post.Requests;
using CrewlyAPI.Shared.Services.File.Requests;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post;

public static class PostEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapPostEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/post").WithTags("Post");

        // ================================= [POST ENDPOINTS] ================================= //

        group.MapGet("/", async ([AsParameters] GetPostsRequest dto, IPostService postService, ClaimsPrincipal user) => // get posts
        { 
            var feed = await postService
                .GetPostsAsync(dto.Page, dto.Type ?? "all", dto.Tags, dto.GameId, dto.Search, dto.Username, user);

            return Results.Ok(new
            {
                success = true,
                posts = feed.Posts,
                hasMore = feed.HasMore
            });
        })
        .AllowAnonymous();
        
        group.MapGet("/{id:int}", async (int id, IPostService postService, ClaimsPrincipal user) => // get post by id
            Results.Ok(new
            {
                success = true,
                post = await postService.GetPostByIdAsync(id, user)
            }))
            .AllowAnonymous();
        
        group.MapPost("/", async ([FromForm] CreatePostRequest dto, [FromForm] UploadFileRequest? file, IPostService postService, ClaimsPrincipal user) => // create post
            Results.Ok(new
            {
                success = true,
                post = await postService.CreatePostAsync(dto, file?.file, user)
            }))
            .DisableAntiforgery()
            .RequireAuthorization();
        
        group.MapPost("/{id:int}/like", async (int id, IPostService postService, ClaimsPrincipal user) => // like post
            Results.Ok(new
            {
                success = true,
                liked = await postService.LikePostAsync(id, user)
            }))
            .RequireAuthorization();
        
        group.MapPost("/{id:int}/share", async (int id, IPostService postService, ClaimsPrincipal user) => // share post
            {
                await postService.SharePostAsync(id, user);

                return Results.Ok(new
                {
                    success = true,
                    message = Messages.Info.POST_SHARED
                });
            })
            .AllowAnonymous();
        
        group.MapPatch("/{id:int}", async ([FromForm] UpdatePostRequest dto, [FromForm] UploadFileRequest? file, int id, IPostService postService, ClaimsPrincipal user) => // update post
            Results.Ok(new
            {
                success = true,
                updatedPost = await postService.UpdatePostAsync(dto, file?.file, id, user)
            }))
            .DisableAntiforgery()
            .RequireAuthorization();
        
        group.MapPost("/{id:int}/follow", async (int id, IPostService postService, ClaimsPrincipal user) =>
            Results.Ok(new
            {
                success = true,
                followed = await postService.FollowPostAsync(id, user)
            }))
            .RequireAuthorization();
        
        group.MapDelete("/{id:int}", async (int id, IPostService postService, ClaimsPrincipal user) => // delete post
        { 
            await postService.DeletePostAsync(id, user);

            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_DELETED
            });
        }).RequireAuthorization();
        
        // ================================= [COMMENT ENDPOINTS] ================================= //

        group.MapGet("/{id:int}/comment", async (int id, [AsParameters] GetPostCommentsRequest req, IPostService postService, ClaimsPrincipal user) =>
            {
                var result = await postService.GetPostCommentsAsync(id, user, req.Page, req.ParentCommentId);
                return Results.Ok(new
                {
                    success = true,
                    comments = result.Comments,
                    hasMore = result.HasMore
                });
            })
            .AllowAnonymous();

        group.MapPost("/{id:int}/comment", async (CreatePostCommentRequest dto, int id, IPostService postService, ClaimsPrincipal user) => // create post comment
            Results.Ok(new
            {
                success = true,
                newPostComment = await postService.CreatePostCommentAsync(dto, id, user)
            }))
            .RequireAuthorization();

        group.MapPost("/{postId:int}/comment/{commentId:int}/like", async (int postId, int commentId, IPostService postService, ClaimsPrincipal user) => // like post comment
            Results.Ok(new
            {
                success = true,
                liked = await postService.LikePostCommentAsync(postId, commentId, user)
            }))
            .RequireAuthorization();
        
        group.MapPatch("/{postId:int}/comment/{commentId:int}", async (
            UpdatePostCommentRequest dto,
            int postId,
            int commentId,
            IPostService postService,
            ClaimsPrincipal user
        ) =>
            Results.Ok(new
            {
                success = true,
                updatedComment = await postService.UpdatePostCommentAsync(dto, postId, commentId, user)
            }))
            .RequireAuthorization();
        
        group.MapDelete("/{postId:int}/comment/{commentId:int}", async (int postId, int commentId, IPostService postService, ClaimsPrincipal user) => // delete post comment
        { 
            await postService.DeletePostCommentAsync(postId, commentId, user);

            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_DELETED
            });
        }).RequireAuthorization();
        
        // ================================= [COMMENT ENDPOINTS] ================================= //
    }
}