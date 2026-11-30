namespace CrewlyAPI.Shared.Mappers.Responses.User;

public class UserCompactResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; } = string.Empty;
}