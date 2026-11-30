namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DcServerRatingResponse
{
    public int Id { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    public string AvatarUrl { get; set; } = string.Empty;
    
    public int Rating { get; set; }
    
    public string? Text { get; set; } = string.Empty;
    
    public bool Liked { get; set; }

    public int Likes { get; set; }
    
    public DateTime Date { get; set; }
}