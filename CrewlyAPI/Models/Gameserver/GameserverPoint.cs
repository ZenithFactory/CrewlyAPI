using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_points")]
[Index("GameServerId", Name = "GAMESERVERPOINTS_TO_GAMESERVER_ID")]
public partial class GameserverPoint
{
    [Key]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    public int Points { get; set; }

    public int Level { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverPoints")]
    public virtual Gameserver GameServer { get; set; } = null!;
}
