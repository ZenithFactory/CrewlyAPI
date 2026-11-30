using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_notifications")]
[Index("AdminId", Name = "USERS_NOTIFICATIONS_ADMIN_ID")]
[Index("UserId", Name = "USERS_NOTIFICATIONS_USERS_USERID")]
public partial class UserNotification
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    /// <summary>
    /// 0 Info
    /// 1 Warning
    /// 2 Sanction
    /// 3 Success
    /// </summary>
    public int Type { get; set; }

    [StringLength(128)]
    public string Title { get; set; } = null!;

    [StringLength(256)]
    public string Reason { get; set; } = null!;

    [StringLength(1024)]
    public string Message { get; set; } = null!;

    [Column("AdminID")]
    public int? AdminId { get; set; }

    [StringLength(64)]
    public string Distributed { get; set; } = null!;

    [StringLength(64)]
    public string Status { get; set; } = null!;

    public bool Viewed { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }
}
