using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class UpdateGameServerBadgesRequest
{
    [Required]
    public List<int> BadgeAwardIds { get; set; } = [];
}