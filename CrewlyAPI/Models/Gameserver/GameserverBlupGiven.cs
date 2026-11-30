using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_blup_given")]
[Index("GameServerId", Name = "GAMESERVER_BLUP_GIVEN_GAMESERVERID_TO_GAMESERVERS_ID")]
[Index("UserId", Name = "GAMESERVER_BLUP_GIVEN_USERIS_TO_USERSID")]
public partial class GameserverBlupGiven
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    public int UserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverBlupGivens")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverBlupGivens")]
    public virtual User User { get; set; } = null!;
}
