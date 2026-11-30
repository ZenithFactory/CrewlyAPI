using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class ConnectDiscordRequest
{
    [Required]
    [Range(0, int.MaxValue)]
    public int DiscordServerId { get; set; }
}