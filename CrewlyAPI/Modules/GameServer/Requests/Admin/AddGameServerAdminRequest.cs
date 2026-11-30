using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests.Admin;

public class AddGameServerAdminRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;
}