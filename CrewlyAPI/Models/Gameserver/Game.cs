using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("games")]
public partial class Game
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(64)]
    public string Name { get; set; } = null!;

    public sbyte SupportServer { get; set; }

    [InverseProperty("Game")]
    public virtual ICollection<Gameserver> Gameservers { get; set; } = new List<Gameserver>();

    [InverseProperty("Game")]
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    [InverseProperty("Game")]
    public virtual ICollection<UserFavouriteGame> UserFavouriteGames { get; set; } = new List<UserFavouriteGame>();
}
