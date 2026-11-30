using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_invited")]
[Index("InvitedByUserId", Name = "USERS_INVITE_INVITEDBY_TO_USERSID")]
[Index("UserId", Name = "USER_INVITED_TO_USERSID")]
public partial class UserInvited
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("InvitedByUserID")]
    public int InvitedByUserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }

    public virtual User? InvitedByUser { get; set; }
}
