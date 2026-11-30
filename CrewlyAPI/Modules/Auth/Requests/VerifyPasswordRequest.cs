using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class VerifyPasswordRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    public string Password { get; init; } = string.Empty;
}