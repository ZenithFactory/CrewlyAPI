using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class UpdateGameServerRequest
{
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(64, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_64")]
    public string? Name { get; init; } 

    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(128, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_128")]
    public string? Motto { get; init; } 

    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    [MaxLength(1024, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_1024")]
    public string? Description { get; init; } 
}