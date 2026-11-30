using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_logs")]
public partial class GameserverLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameServerId { get; set; }

    [StringLength(128)]
    public string Action { get; set; } = null!;

    [StringLength(1024)]
    public string Value { get; set; } = null!;

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }

    public virtual Gameserver? GameServer { get; set; }
}
