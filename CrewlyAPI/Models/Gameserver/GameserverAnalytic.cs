using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_analytics")]
[Index("GameServerId", Name = "GAMESERVER_ANALYTICS_GAMESERVERID_TO_GAMESERVERSID")]
public partial class GameserverAnalytic
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    [StringLength(128)]
    public string Date { get; set; } = null!;

    public int Views { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverAnalytics")]
    public virtual Gameserver GameServer { get; set; } = null!;
}
