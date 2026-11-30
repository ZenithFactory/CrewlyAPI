using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class GameServerButtonRequest
{
    [Required]
    [MinLength(3)]
    public string Text { get; set; } = string.Empty;

    [Required]
    public string Url { get; set; } = string.Empty;
}