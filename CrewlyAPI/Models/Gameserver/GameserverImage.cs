using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_images")]
[Index("GameServerId", Name = "GAMESERVERIMGS_TO_GAMESERVERS_ID")]
public partial class GameserverImage
{
    [Key]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    [StringLength(128)]
    public string Url { get; set; } = null!;

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverImages")]
    public virtual Gameserver GameServer { get; set; } = null!;
}
