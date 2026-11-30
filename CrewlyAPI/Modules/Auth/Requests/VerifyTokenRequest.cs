using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth.Requests;

public class VerifyTokenRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [StringLength(6)]
    public string Token { get; init; } = string.Empty;
}