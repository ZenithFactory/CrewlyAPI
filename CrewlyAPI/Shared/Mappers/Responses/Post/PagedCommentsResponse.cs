namespace CrewlyAPI.Shared.Mappers.Responses.Post;

public class PagedCommentsResponse
{
    public List<CommentResponse> Comments { get; set; } = [];
    public bool HasMore { get; set; }
}