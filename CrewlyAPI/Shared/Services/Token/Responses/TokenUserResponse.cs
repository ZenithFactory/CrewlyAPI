namespace CrewlyAPI.Shared.Services.Token.Responses;

public class TokenUserResponse
{
    public int Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public bool Moderator { get; init; }
    public bool Disabled { get; init; }
    public bool Verified { get; init; }
    public DateTime ValidTo { get; init; }
}