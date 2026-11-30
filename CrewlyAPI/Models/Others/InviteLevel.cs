using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("invite_levels")]
public partial class InviteLevel
{
    [Key]
    public int Level { get; set; }

    public int Threshold { get; set; }

    public int Reward { get; set; }

    [InverseProperty("LevelNavigation")]
    public virtual ICollection<UserInviteLevel> UserInviteLevels { get; set; } = new List<UserInviteLevel>();
}
