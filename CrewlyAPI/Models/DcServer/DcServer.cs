using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server")]
[Index("CategoryId", Name = "DCSERVERS_CATEGORIES_TO_CATEGORIESID")]
[Index("DiscordInvite", Name = "DiscordInvite", IsUnique = true)]
[Index("UserId", Name = "UserID", IsUnique = true)]
public partial class DcServer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(64)]
    public string DiscordInvite { get; set; } = null!;

    [StringLength(32)]
    public string DiscordGuildId { get; set; } = null!;

    [StringLength(64)]
    public string DiscordGuildName { get; set; } = null!;

    [StringLength(128)]
    public string? DiscordGuildIcon { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(1024)]
    public string Description { get; set; } = null!;

    [Column("CategoryID")]
    public int CategoryId { get; set; }

    [Column("BannerURL")]
    [StringLength(128)]
    public string BannerUrl { get; set; } = null!;

    [StringLength(32)]
    public string? PartnerCode { get; set; }

    public bool Highlighted { get; set; }

    [Column()]
    public DateTime? HighlightedUntil { get; set; }

    public bool Verified { get; set; }

    public bool Disabled { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("DcServers")]
    public virtual DcServerCategory Category { get; set; } = null!;

    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerBadge> DcServerBadges { get; set; } = new List<DcServerBadge>();

    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerBlupGiven> DcServerBlupGivens { get; set; } = new List<DcServerBlupGiven>();

    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerClapGiven> DcServerClapGivens { get; set; } = new List<DcServerClapGiven>();

    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerComment> DcServerComments { get; set; } = new List<DcServerComment>();



    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerTheme> DcServerThemes { get; set; } = new List<DcServerTheme>();

    [InverseProperty("Dcserver")]
    public virtual ICollection<DcServerWealth> DcServerWealths { get; set; } = new List<DcServerWealth>();

    [InverseProperty("DiscordServer")]
    public virtual ICollection<DcServerRating> DcServerRatings { get; set; } = new List<DcServerRating>();

    [Column("purchased_badge_slots")]
    public int? PurchasedBadgeSlots { get; set; }
    
    [Column("purchased_link_slots")]
    public int? PurchasedLinkSlots { get; set; }
    
    [Column("grid_id")]
    public int? GridId { get; set; }
    
    [ForeignKey("GridId")]
    public virtual DcServerGrid? DcServerGrid { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("DcServer")]
    public virtual User User { get; set; } = null!;
}
