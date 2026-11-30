using CrewlyAPI.Shared.Mappers.Responses.Feed;

namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class PagedFeedItemResponse
{
    public List<FeedItemResponse> Posts { get; set; } = [];
    public bool HasMore { get; set; }
}