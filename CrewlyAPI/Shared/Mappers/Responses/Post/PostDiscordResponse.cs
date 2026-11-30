using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Shop;

namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class PostDiscordResponse
{
    public int Id { get; init; }
    public string DiscordGuildName { get; init; } = string.Empty;
    public string DiscordIcon { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public List<ActiveStyleResponse> Styles { get; init; } = [];
    public DcServerDataResponse? Data { get; init; }
    public float AvgRating { get; init; }
    public float TotalRating { get; init; }
}