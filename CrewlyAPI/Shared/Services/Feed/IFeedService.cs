using System.Security.Claims;
using CrewlyAPI.Shared.Mappers.Responses.Post;

namespace CrewlyAPI.Shared.Services.Feed;

public interface IFeedService
{
    /// <summary>
    /// Generate a personalized or cold-start feed for the user.
    /// </summary>
    Task<PagedFeedItemResponse> GetFeedAsync(int page, string type, string? tags, int? gameId, string? search, string? username, ClaimsPrincipal user);

    /// <summary>
    /// Recalculates the global base scores for active posts. Executed periodically by a background process.
    /// </summary>
    Task RecalculatePostBaseScoresAsync();
}