using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("awards")]
public partial class Award
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(128)]
    public string Name { get; set; } = null!;

    [StringLength(256)]
    public string Description { get; set; } = null!;

    [StringLength(512)]
    public string Subdescription { get; set; } = null!;

    [StringLength(64)]
    public string Image { get; set; } = null!;

    [InverseProperty("Award")]
    public virtual ICollection<UserAward> UserAwards { get; set; } = new List<UserAward>();
}
