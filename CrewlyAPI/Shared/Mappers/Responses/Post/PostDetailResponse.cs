using CrewlyAPI.Shared.Mappers.Responses.Game;
using CrewlyAPI.Shared.Mappers.Responses.Tag;
using CrewlyAPI.Shared.Mappers.Responses.User;

namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class PostDetailResponse
{
    public int Id { get; init; }
    public string? Title { get; init; }
    public string Text { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public string? Attachment { get; init; }
    public int Views { get; init; }
    public bool ShowDiscord { get; init; }
    public string? DiscordName { get; init; }
    public int? Likes { get; init; }
    public int? Shares { get; init; }
    public int? CommentCount { get; init; }
    public GameResponse Game { get; init; } = new();
    public UserCompactResponse User { get; init; } = new();
    public List<TagResponse?> Tags { get; init; } = [];
    public bool Liked { get; init; }
    public PostServerResponse? Server { get; init; }
    public PostDiscordResponse? DiscordServer { get; init; }
}