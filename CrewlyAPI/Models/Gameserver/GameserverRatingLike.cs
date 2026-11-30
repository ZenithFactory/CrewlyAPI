using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_rating_likes")]
[Index(nameof(UserId), nameof(GameserverRatingId), IsUnique = true)]
public partial class GameserverRatingLike
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameserverRatingId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(GameserverRatingId))]
    [InverseProperty(nameof(GameserverRating.Likes))]
    public virtual GameserverRating GameserverRating { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; } = null!;
}