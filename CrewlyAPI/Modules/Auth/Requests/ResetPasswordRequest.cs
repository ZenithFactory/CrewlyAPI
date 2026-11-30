using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class ResetPasswordRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    [Compare("Password", ErrorMessage = nameof(ErrorMessages.PASSWORDS_NOT_EQUAL))]
    public string PasswordAgain { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [StringLength(6)]
    public string Token { get; init; } = string.Empty;
}