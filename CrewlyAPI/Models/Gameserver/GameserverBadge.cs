using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_badges")]
[Index("Key", Name = "GAMESERVER_BADGE_KEY", IsUnique = true)]
public partial class GameserverBadge
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("key")]
    [StringLength(64)]
    public string Key { get; set; } = string.Empty;

    [Column("imgPath")]
    public string ImgPath { get; set; } = string.Empty;

    [InverseProperty("Badge")]
    public virtual ICollection<GameserverBadgeAward> GameserverBadgeAwards { get; set; } = new List<GameserverBadgeAward>();
}