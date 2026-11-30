namespace CrewlyAPI.Shared.Mappers.Responses.User;

public class UserAwardResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Image { get; init; }
}