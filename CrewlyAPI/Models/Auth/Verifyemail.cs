using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("verifyemails")]
[Index("UserId", Name = "VERIFYEMAILS_USER_TO_USERS")]
public partial class Verifyemail
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(32)]
    public string Token { get; set; } = null!;

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }
}
