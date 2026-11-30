using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;

namespace CrewlyAPI.Shared.Mappers.Responses.User;

public class UserDetailResponse
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Discord { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string Description { get; init; } = string.Empty;
    public sbyte Moderator { get; init; }
    public List<UserAwardResponse> Awards { get; init; } = [];
    public List<UserFavouriteGameResponse> FavouriteGames { get; init; } = [];
    public IEnumerable<PostServerResponse> GameServer { get; init; } = [];
    public DcServerDetailedResponse? DiscordServer { get; init; }
}