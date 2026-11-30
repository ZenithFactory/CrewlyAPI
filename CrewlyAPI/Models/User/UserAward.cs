using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_awards")]
[Index("AwardId", Name = "USER_AWARDS_AWARD_TO_AWARDS")]
[Index("UserId", Name = "USER_AWARDS_USER_TO_USERS")]
public partial class UserAward
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("AwardID")]
    public int AwardId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("AwardId")]
    [InverseProperty("UserAwards")]
    public virtual Award Award { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserAwards")]
    public virtual User User { get; set; } = null!;
}
