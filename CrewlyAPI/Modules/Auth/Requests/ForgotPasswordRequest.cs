using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class ForgotPasswordRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.INVALID_CREDENTIALS))]
    [EmailAddress(ErrorMessage = nameof(ErrorMessages.INVALID_CREDENTIALS))]
    public string Email { get; init; } = string.Empty;
}