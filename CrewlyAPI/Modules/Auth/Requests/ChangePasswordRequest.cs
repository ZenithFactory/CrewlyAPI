using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    public string CurrentPassword { get; init; } = string.Empty;
    
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    public string NewPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    [Compare("NewPassword", ErrorMessage = nameof(ErrorMessages.PASSWORDS_NOT_EQUAL))]
    public string NewPasswordAgain { get; init; } = string.Empty;
}