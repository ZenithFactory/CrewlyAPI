using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class LoginUserRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    public string Identifier { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    public bool RememberMe { get; init; }
    
    public string? RedirectUrl { get; init; } = string.Empty;
}