using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_points_given")]
[Index("GameServerId", Name = "GAMESERVERPONTSGIVEN_GAMESERVER_TO_GAMESERVERID")]
[Index("UserId", Name = "GAMESERVERPONTSGIVEN_USERSID_TO_USERSID")]
public partial class GameserverPointsGiven
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    public int UserId { get; set; }

    public int Amount { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverPointsGivens")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverPointsGivens")]
    public virtual User User { get; set; } = null!;
}
