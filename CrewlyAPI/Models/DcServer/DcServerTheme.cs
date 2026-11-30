using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_theme")]
[Index("DcserverId", Name = "DC_SERVER_THEME_DCSERVERID_TO_DC_SERVERS_ID")]
[Index("DcserverThemeId", Name = "DC_SERVER_THEME_DCSERVERTHEMEID_TO_DC_SERVER_THEMES_ID")]
public partial class DcServerTheme
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("DCServerID")]
    public int DcserverId { get; set; }

    [Column("DCServerThemeID")]
    public int DcserverThemeId { get; set; }

    public bool Visible { get; set; }

    [Column()]
    public DateTime Datet { get; set; }

    [ForeignKey("DcserverId")]
    [InverseProperty("DcServerThemes")]
    public virtual DcServer Dcserver { get; set; } = null!;

    [ForeignKey("DcserverThemeId")]
    [InverseProperty("DcServerThemes")]
    public virtual DcServerTheme1 DcserverTheme { get; set; } = null!;
}
