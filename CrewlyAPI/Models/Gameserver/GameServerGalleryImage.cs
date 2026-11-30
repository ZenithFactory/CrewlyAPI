using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("gameserver_gallery_images")]
public class GameserverGalleryImage
{
    public int Id { get; set; }
    public int GameServerId { get; set; }
    public Gameserver GameServer { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
    public int Order { get; set; }
    public DateTime UploadedAt { get; set; }
}