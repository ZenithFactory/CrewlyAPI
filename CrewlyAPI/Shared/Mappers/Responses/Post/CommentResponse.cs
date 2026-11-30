namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class CommentResponse
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string Text { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public int? ParentCommentId { get; init; }
    public int Likes { get; init; }
    public bool Liked { get; init; }
    public int CommentCount { get; init; }
    public bool HasMore { get; set; }
}