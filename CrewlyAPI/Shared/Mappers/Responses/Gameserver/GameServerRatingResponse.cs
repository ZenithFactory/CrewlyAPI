namespace CrewlyAPI.Shared.Mappers.Responses.Gameserver;

public class RatingResponse
{
    public int Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string? AvatarUrl { get; init; }

    public int Rating { get; init; }

    public string? Text { get; init; }

    public int LikesCount { get; set; }
    
    public bool Liked { get; set; }

    public DateTime Date { get; init; }
}