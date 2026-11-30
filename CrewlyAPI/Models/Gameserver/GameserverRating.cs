using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_ratings")]
[Index("GameServerId", Name = "GAMESERVER_RATINS_TO_GANESERVERS_ID")]
[Index("UserId", Name = "GAMESERVER_RATINS_TO_USERID")]
public partial class GameserverRating
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameServerId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverRatings")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverRatings")]
    public virtual User User { get; set; } = null!;

    [InverseProperty(nameof(GameserverRatingLike.GameserverRating))]
    public virtual ICollection<GameserverRatingLike> Likes { get; set; } = new List<GameserverRatingLike>();
}
