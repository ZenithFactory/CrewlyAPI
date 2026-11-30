using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("easter_egg_user_claims")]
[Index("EggId", Name = "EASTER_EGG_EGGID_TO_EGGSID")]
[Index("UserId", Name = "EASTER_EGG_USERID_TO_USERSID")]
public partial class EasterEggUserClaim
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int EggId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("EggId")]
    [InverseProperty("EasterEggUserClaims")]
    public virtual EasterEgg Egg { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("EasterEggUserClaims")]
    public virtual User User { get; set; } = null!;
}
