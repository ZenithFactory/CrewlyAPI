using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.DiscordServer.Requests;

public class CreateCommentRequest
{
    [Required]
    [MaxLength(512, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_512")]
    public string Text { get; init; } = string.Empty;
}