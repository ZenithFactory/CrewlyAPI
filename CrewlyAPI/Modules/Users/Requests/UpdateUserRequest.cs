using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.Users.Requests;

public class UpdateUserRequest
{
    public string? Username { get; init; } = string.Empty;
    
    public string? Discord { get; init; } = string.Empty;
}