namespace CrewlyAPI.Shared.Mappers.Responses.Gameserver;

public class GameServerBadgeResponse
{
    public int Id { get; init; }
    public string Key { get; init; } = string.Empty;
    public string? ImgPath { get; init; }
    public bool IsActive { get; init; }
    public int Position { get; init; }
    public DateTime AwardedAt { get; init; }
}