using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class UpdateGameServerGalleryOrderRequest
{
    [Required]
    public List<int> ImageIds { get; set; } = [];
}