namespace CrewlyAPI.Shared.Services.Notification;

public class NotificationData
{
    public string? Path { get; set; } = string.Empty;
}

public class LikeOnPostData : NotificationData
{
    public string PostId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}

public class CommentOnPostData : NotificationData
{
    public string PostId { get; set; } = string.Empty;
    public string CommentId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}

public class LikeOnCommentData : NotificationData
{
    public string PostId { get; set; }= string.Empty;
    public string CommentId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}

public class CommentOnCommentData : NotificationData
{
    public string PostId { get; set; } = string.Empty;
    public string CommentId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}

public class RatingOnGameServerData : NotificationData
{
    public string ServerId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}

public class RatingOnDiscordServerData : NotificationData
{
    public string ServerId { get; set; } = string.Empty;
    public string ActorUsername { get; set; } = string.Empty;
}