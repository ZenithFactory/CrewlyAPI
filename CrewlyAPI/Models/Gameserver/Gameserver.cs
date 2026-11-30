using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameservers")]
[Index("GameId", Name = "GAMESERVER_GAMEID_TO_GAMESID")]
[Index("UserId", Name = "GAMESERVER_USERID_TO_USERSID")]
[Index("Name", Name = "Name", IsUnique = true)]
[Index("GridId", Name = "GAMESERVER_GRIDID_TO_GAMESERVER_GRIDSID", IsUnique = true)]
public partial class Gameserver
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    [StringLength(64)]
    public string Name { get; set; } = null!;

    [StringLength(128)]
    public string? Motto { get; set; }

    [StringLength(2048)]
    public string Description { get; set; } = null!;

    [StringLength(32)]
    public string Ip { get; set; } = null!;

    public int? DiscordServerId { get; set; }

    [StringLength(64)]
    public string? DiscordInvite { get; set; }

    [StringLength(512)]
    public string Logo { get; set; } = null!;

    [StringLength(128)]
    public string Banner { get; set; } = null!;

    public bool Authenticated { get; set; } = false;

    public int PurchasedGallerySlots { get; set; }

    [Column("purchased_badge_slots")]
    public int PurchasedBadgeSlots { get; set; }
    
    [Column("purchased_link_slots")]
    public int PurchasedLinkSlots { get; set; }

    [Column("grid_id")]
    public int? GridId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("GameId")]
    [InverseProperty("Gameservers")]
    public virtual Game Game { get; set; } = null!;

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverAdministrator> GameserverAdministrators { get; set; } = new List<GameserverAdministrator>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverAnalytic> GameserverAnalytics { get; set; } = new List<GameserverAnalytic>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverBlupGiven> GameserverBlupGivens { get; set; } = new List<GameserverBlupGiven>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverButton> GameserverButtons { get; set; } = new List<GameserverButton>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverImage> GameserverImages { get; set; } = new List<GameserverImage>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverPoint> GameserverPoints { get; set; } = new List<GameserverPoint>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverPointsGiven> GameserverPointsGivens { get; set; } = new List<GameserverPointsGiven>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverRating> GameserverRatings { get; set; } = new List<GameserverRating>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverWealth> GameserverWealths { get; set; } = new List<GameserverWealth>();

    [InverseProperty("Server")]
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverLog> GameserverLogs { get; set; } = new List<GameserverLog>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverComment> GameserverComments { get; set; } = new List<GameserverComment>();

    public ICollection<GameserverGalleryImage> GameserverGalleryImages { get; set; } = new List<GameserverGalleryImage>();

    [InverseProperty("GameServer")]
    public virtual ICollection<GameserverBadgeAward> GameserverBadgeAwards { get; set; } = new List<GameserverBadgeAward>();

    [ForeignKey("UserId")]
    [InverseProperty("Gameservers")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("GridId")]
    [InverseProperty("Gameserver")]
    public virtual GameserverGrid? Grid { get; set; } = null!;
}
