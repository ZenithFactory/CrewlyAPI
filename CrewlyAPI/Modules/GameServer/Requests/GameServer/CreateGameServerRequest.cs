using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class CreateGameServerRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [Range(0, int.MaxValue)]
    public int? GameId { get; init; }

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(64, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_64")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(1024, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_1024")]
    public string Description { get; init; } = string.Empty;

    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(128, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_128")]
    public string? Motto { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(3, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_3")]
    public string Ip { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int? DiscordServerId { get; init; }

    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(64, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_64")]
    public string? DiscordInvite { get; init; } = string.Empty;
    
    [Required]
    public IFormFile Logo { get; init; }
    
    public IFormFile Banner { get; init; }
}