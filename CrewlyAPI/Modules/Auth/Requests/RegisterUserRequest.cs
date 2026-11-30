using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class RegisterUserRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(3, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_3")]
    [MaxLength(20, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_20")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [EmailAddress(ErrorMessage = nameof(ErrorMessages.INVALID_CREDENTIALS))]
    [MinLength(5, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_5")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    [RegularExpression(@".*@gmail\.com$", ErrorMessage = nameof(ErrorMessages.ONLY_GMAIL_REGISTRATION_ALLOWED))]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    public string Password { get; init; } = string.Empty;
    
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    [MaxLength(50, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_50")]
    [Compare("Password", ErrorMessage = nameof(ErrorMessages.PASSWORDS_NOT_EQUAL))]
    public string PasswordAgain { get; init; } = string.Empty;
    
    public string? Referral { get; init; }
}