using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_buttons")]
[Index("GameServerId", Name = "GAMESERVERBTNS_TO_GAMESERVERS_ID")]
public partial class GameserverButton
{
    [Key]
    public int Id { get; set; }

    public int GameServerId { get; set; }

    [StringLength(32)]
    public string Text { get; set; } = null!;

    [StringLength(64)]
    public string Url { get; set; } = null!;

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverButtons")]
    public virtual Gameserver GameServer { get; set; } = null!;
}
