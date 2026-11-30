namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DiscordGuild
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public string? Icon { get; init; }
    public int? MemberCount { get; init; }
    public int? OnlineCount { get; init; }
}