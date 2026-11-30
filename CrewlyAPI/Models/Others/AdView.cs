using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("ad_views")]
[Index("UserId", Name = "UserID")]
public partial class AdView
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    public sbyte Viewed { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AdViews")]
    public virtual User? User { get; set; }
}
