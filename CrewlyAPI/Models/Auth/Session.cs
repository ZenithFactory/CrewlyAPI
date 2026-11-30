using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("sessions")]
[Index("UserId", Name = "session_userid_to_users_id")]
public partial class Session
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(32)]
    public string Token { get; set; } = null!;

    [StringLength(255)]
    public string Ip { get; set; } = null!;

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Sessions")]
    public virtual User User { get; set; } = null!;
}
