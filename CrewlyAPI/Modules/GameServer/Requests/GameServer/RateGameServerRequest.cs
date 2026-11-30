using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class RateGameServerRequest
{
    [Required]
    [Range(1, 5, ErrorMessage = nameof(ErrorMessages.MUST_BETWEEN_1_TO_5))]
    public int Rating { get; init; }

    public string? Comment { get; set; }
}