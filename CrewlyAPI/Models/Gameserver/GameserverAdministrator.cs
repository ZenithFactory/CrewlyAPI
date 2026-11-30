using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_administrators")]
[Index("UserId", Name = "GAMESERVER_ADMINISTORS_USERID_TO_USERSID")]
[Index("GameServerId", Name = "GAMESERVER_ADMINISTRATORS_GAMESERVERID_TO_GAMESERVERSID")]
public partial class GameserverAdministrator
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    public int UserId { get; set; }

    public int AccessLevel { get; set; }

    [Column("Date")]
    public DateTime? Date { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverAdministrators")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverAdministrators")]
    public virtual User User { get; set; } = null!;
}
