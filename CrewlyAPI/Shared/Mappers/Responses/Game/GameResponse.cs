namespace CrewlyAPI.Shared.Mappers.Responses.Game;

public class GameResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool SupportServer { get; init; }
}