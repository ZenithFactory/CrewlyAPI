using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.DiscordServer.Requests;

public class UpdateDiscordServerRequest
{
    public List<int>? Badges { get; init; }
    
    [Url(ErrorMessage = nameof(ErrorMessages.INVALID_URL_FORMAT))]
    [RegularExpression(@"^(https:\/\/discord\.gg\/|https:\/\/discord\.com\/invite\/).+$", 
        ErrorMessage = nameof(ErrorMessages.INVALID_DISCORD_INVITE_LINK))]
    public string? DiscordLink { get; init; }
    
    [MaxLength(1024, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_1024")]
    [MinLength(16, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_16")]
    public string? Description { get; init; }

    public int? CategoryId { get; init; }
    
    public int? ThemeId { get; init; }
}