using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("easter_egg")]
public partial class EasterEgg
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("page")]
    public string Page { get; set; } = null!;

    [StringLength(64)]
    public string LocationClass { get; set; } = null!;

    public int Points { get; set; }

    [Column()]
    public DateTime AvailableFrom { get; set; }

    [Column()]
    public DateTime AvailableUntil { get; set; }

    [InverseProperty("Egg")]
    public virtual ICollection<EasterEggUserClaim> EasterEggUserClaims { get; set; } = new List<EasterEggUserClaim>();
}
