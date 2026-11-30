using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class GameServerCommentRequest
{
    [Required]
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(512, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_512")]
    public string Text { get; init; } = string.Empty;
}