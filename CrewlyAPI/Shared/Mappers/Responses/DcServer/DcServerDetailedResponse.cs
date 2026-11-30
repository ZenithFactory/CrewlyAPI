using System.Text.Json.Serialization;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;

namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DcServerDetailedResponse
{
    public int Id { get; init; }
    public string DiscordInvite { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string? BannerUrl { get; init; }
    public DateTime CreatedAt { get; init; }
    public double Rating { get; init; }
    public int RatingGiven { get; init; }
    public List<DcServerBadgeResponse> Badges { get; init; } = [];
    public DcServerDataResponse? DiscordData { get; init; } = new();
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ActiveStyleResponse>? Styles { get; init; }
    public int? TopRank { get; set; }
    public Dictionary<int, int> RatingBreakdown { get; init; } = [];
    public List<DcServerRatingResponse?> Ratings { get; init; } = [];
    public DcServerGridResponse? Grid { get; init; }
    public List<PostDetailResponse> News { get; init; } = [];
}