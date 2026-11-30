using CrewlyAPI.Shared.Mappers.Responses.Shop;

namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class PostServerResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Motto { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Ip { get; init; } = string.Empty;
    public int? DiscordServerId { get; init; }
    public string DiscordInvite { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public string? Banner { get; init; }
    //public List<ActiveStyleResponse> Styles { get; init; } = [];
}