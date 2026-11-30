using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class GetGameServersRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int Page { get; init; } = 1;
}