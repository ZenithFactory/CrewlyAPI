using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.DiscordServer.Requests;

public class RateDiscordServerRequest
{
    [Required]
    [Range(1, 5, ErrorMessage = nameof(ErrorMessages.MUST_BETWEEN_1_TO_5))]
    public int Rating { get; init; }
    
    [MaxLength(255)]
    public string? Comment { get; set; } = string.Empty;
}