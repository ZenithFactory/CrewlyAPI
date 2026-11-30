using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_playercount")]
public partial class GameserverPlayercount
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("gameserver_id")]
    public int GameserverId { get; set; }

    [Column("playercount")]
    public int Playercount { get; set; }
}
