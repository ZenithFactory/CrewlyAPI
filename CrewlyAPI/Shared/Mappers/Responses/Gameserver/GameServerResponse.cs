using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Services.GameStatistics;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;

namespace CrewlyAPI.Shared.Mappers.Responses.Gameserver;

public class GameServerResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Motto { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Ip { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public string? Banner { get; init; }
    public string? DiscordInvite { get; init; }
    public PostDiscordResponse? DiscordServer { get; init; }
    public string? Game { get; init; }
    public double? Rating { get; init; }
    public int RatingGiven { get; init; }
    public int RatingCount { get; set; }
    public Dictionary<int, int> RatingBreakdown { get; set; } = new();
    public int? TopRank { get; set; }
    public List<PostDetailResponse> News { get; set; } = [];
    public List<GameServerBadgeResponse> Badges { get; set; } = [];
    public List<RatingResponse> Ratings { get; set; } = [];
    public bool Verified { get; init; }
    public DateTime CreatedAt { get; init; }
    public GameStatisticsResult? Statistics { get; init; }
    public List<GameServerButtonResponse> Links { get; init; } = [];
    //public List<CommentResponse> Comments { get; init; } = [];
    public List<ActiveStyleResponse> Styles { get; init; } = [];
    public List<GameServerGalleryImageResponse> Gallery { get; init; } = [];
    public GameServerGridResponse? Grid { get; init; }
}