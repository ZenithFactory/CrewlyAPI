using System.Security.Claims;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.Post.Requests;
using CrewlyAPI.Shared.Mappers.Responses.Post;

namespace CrewlyAPI.Modules.Post;

public interface IPostService
{
    Task<PagedFeedItemResponse> GetPostsAsync(int page, string type, string? tags, int? gameId, string? search, string? username, ClaimsPrincipal user);
    Task<PostDetailResponse> GetPostByIdAsync(int id, ClaimsPrincipal user);
    Task<PostDetailResponse> CreatePostAsync(CreatePostRequest dto, IFormFile? file, ClaimsPrincipal user);
    Task<bool> LikePostAsync(int id, ClaimsPrincipal user);
    Task SharePostAsync(int id, ClaimsPrincipal user);
    Task<PostDetailResponse> UpdatePostAsync(UpdatePostRequest dto, IFormFile? file, int id, ClaimsPrincipal user);
    Task<bool> FollowPostAsync(int id, ClaimsPrincipal user);
    Task DeletePostAsync(int id, ClaimsPrincipal user);

    Task<PagedCommentsResponse> GetPostCommentsAsync(int id, ClaimsPrincipal user, int? page, int? parentCommentId);
    Task<CommentResponse> CreatePostCommentAsync(CreatePostCommentRequest dto, int id, ClaimsPrincipal user);
    Task<bool> LikePostCommentAsync(int postId, int commentId, ClaimsPrincipal user);
    Task<PostComment> UpdatePostCommentAsync(UpdatePostCommentRequest dto, int postId, int commentId, ClaimsPrincipal user);
    Task DeletePostCommentAsync(int postId, int commentId, ClaimsPrincipal user);
}