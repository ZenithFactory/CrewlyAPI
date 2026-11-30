namespace CrewlyAPI.Modules.DiscordServer.Requests;

public class UpdateDiscordServerGridRequest
{
    public int? ServerInfoCard { get; init; }
    public int? NewsCard { get; init; }
    public int? RatingCard { get; init; }
    public int? SendBlupCard { get; init; }
    public int? CommentsCard { get; init; }
}