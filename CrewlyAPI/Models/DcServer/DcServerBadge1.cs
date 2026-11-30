using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_badges")]
public partial class DcServerBadge1
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(128)]
    public string Name { get; set; } = null!;

    [StringLength(128)]
    public string ClassName { get; set; } = null!;

    [StringLength(32)]
    public string Color { get; set; } = null!;
    
    [Column("imgPath")]
    public string ImgPath { get; set; } = string.Empty;

    [InverseProperty("Badge")]
    public virtual ICollection<DcServerBadge> DcServerBadges { get; set; } = new List<DcServerBadge>();
}
