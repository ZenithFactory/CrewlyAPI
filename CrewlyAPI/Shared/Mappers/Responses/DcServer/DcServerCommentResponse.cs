namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DcServerCommentResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string Text { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public int Likes { get; init; }
    public bool Liked { get; init; }
}