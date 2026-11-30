using CrewlyAPI.Shared.Mappers.Responses.Post;

namespace CrewlyAPI.Shared.Mappers.Responses.Feed;

public enum FeedItemType
{
    Post,
    Ad
}

public class FeedItemResponse
{
    public FeedItemType Type { get; init; }
    public PostDetailResponse? Post { get; init; }
    public AdResponse? Ad { get; init; }
}