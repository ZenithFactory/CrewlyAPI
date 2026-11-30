using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_wealth")]
[Index("GameServerId", Name = "GAMESERVER_WEALTH_GAMESERVERID_TO_GAMESERVERSID")]
public partial class GameserverWealth
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    public int Blups { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverWealths")]
    public virtual Gameserver GameServer { get; set; } = null!;
}
