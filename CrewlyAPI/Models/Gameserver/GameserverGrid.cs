using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_grids")]
public partial class GameserverGrid
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("server_status_position")]
    public int ServerStatusPosition { get; set; }

    [Column("about_server_position")]
    public int AboutServerPosition { get; set; }

    [Column("news_position")]
    public int NewsPosition { get; set; }

    [Column("gallery_position")]
    public int GalleryPosition { get; set; }

    [Column("send_blups_panel_position")]
    public int SendBlupsPanelPosition { get; set; }

    [Column("links_position")]
    public int LinksPosition { get; set; }

    [InverseProperty("Grid")]
    public virtual Gameserver? Gameserver { get; set; }
}