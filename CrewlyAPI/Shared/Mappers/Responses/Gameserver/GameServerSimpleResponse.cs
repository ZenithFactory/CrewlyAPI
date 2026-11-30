using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Services.GameStatistics;

namespace CrewlyAPI.Shared.Mappers.Responses.Gameserver;

public class GameServerSimpleResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Motto { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Ip { get; init; } = string.Empty;
    public string Logo { get; init; } = string.Empty;
    public string Banner { get; init; } = string.Empty;
    public string? DiscordInvite { get; init; }
    public object? Game { get; init; }
    public object? User { get; init; }
}