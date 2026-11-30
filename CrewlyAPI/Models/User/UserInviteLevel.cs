using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[PrimaryKey("UserId", "Level")]
[Table("user_invite_level")]
[Index("Level", Name = "FK_invite_level")]
public partial class UserInviteLevel
{
    [Key]
    public int UserId { get; set; }

    [Key]
    public int Level { get; set; }

    public bool? AnimationShown { get; set; }

    [ForeignKey("Level")]
    [InverseProperty("UserInviteLevels")]
    public virtual InviteLevel LevelNavigation { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserInviteLevels")]
    public virtual User User { get; set; } = null!;
}
