using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("forgotpasswords")]
[Index("UserId", Name = "FORGOT_PASSWORD_TO_USER")]
public partial class Forgotpassword
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(32)]
    public string Token { get; set; } = null!;

    [Column()]
    public DateTime Date
    {
        get => DateTime.SpecifyKind(field, DateTimeKind.Utc); 
        set => field = value.ToUniversalTime();
    }

    [ForeignKey("UserId")]
    [InverseProperty("Forgotpasswords")]
    public virtual User User { get; set; } = null!;
}
