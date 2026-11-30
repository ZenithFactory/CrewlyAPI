namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DcServerDataResponse
{
    public int MemberCount { get; init; }
    public int OnlineCount { get; init; }
    public string GuildName { get; init; } = string.Empty;
    public string? GuildIcon { get; init; } = null;
    public string GuildId { get; init; } = string.Empty;
}