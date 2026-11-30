using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_favourite_games")]
[Index("GameId", Name = "USER_FAVOURITE_GAMES_GAMES_ID")]
[Index("UserId", Name = "USER_FAVOURITE_GAMES_USER_ID")]
public partial class UserFavouriteGame
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("GameID")]
    public int GameId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [ForeignKey("GameId")] 
    public virtual Game Game { get; set; } = null!;

    public virtual User? User { get; set; }
}
