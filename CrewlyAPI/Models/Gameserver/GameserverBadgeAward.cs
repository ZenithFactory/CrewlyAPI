using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_badge_awards")]
[Index("GameServerId", Name = "GS_BADGE_AWARD_GAMESERVERID")]
[Index("BadgeId", Name = "GS_BADGE_AWARD_BADGEID")]
[Index("GameServerId", "BadgeId", Name = "GS_BADGE_AWARD_UNIQUE", IsUnique = true)]
public partial class GameserverBadgeAward
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("gameserverId")]
    public int GameServerId { get; set; }

    [Column("badgeId")]
    public int BadgeId { get; set; }

    [Column("awardedAt")]
    public DateTime AwardedAt { get; set; } = DateTime.UtcNow;

    [Column("isActive")]
    public bool IsActive { get; set; } = false;

    [Column("position")]
    public int Position { get; set; } = 0;

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverBadgeAwards")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("BadgeId")]
    [InverseProperty("GameserverBadgeAwards")]
    public virtual GameserverBadge Badge { get; set; } = null!;
}