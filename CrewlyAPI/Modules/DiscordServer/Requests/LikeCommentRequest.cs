using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.DiscordServer.Requests;

public class LikeCommentRequest
{
    [Required]
    public int CommentId { get; init; }
}