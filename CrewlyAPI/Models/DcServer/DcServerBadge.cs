using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_badge")]
[Index("BadgeId", Name = "DCSERVERBADGES_BADGEID_TO_BADGES_ID")]
[Index("DcserverId", Name = "DCSERVERBADGES_DCSERVERID_TO_DCSERVER_ID")]
public partial class DcServerBadge
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("DCServerID")]
    public int DcserverId { get; set; }

    [Column("BadgeID")]
    public int BadgeId { get; set; }

    public bool Visible { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("BadgeId")]
    [InverseProperty("DcServerBadges")]
    public virtual DcServerBadge1 Badge { get; set; } = null!;

    [ForeignKey("DcserverId")]
    [InverseProperty("DcServerBadges")]
    public virtual DcServer Dcserver { get; set; } = null!;
}
