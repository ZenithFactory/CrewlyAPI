using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("login_attempts")]
public partial class LoginAttempt
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(255)]
    public string? Identifier { get; set; }

    public bool Success { get; set; }

    [StringLength(255)]
    public string UserAgent { get; set; } = null!;

    [StringLength(255)]
    public string Message { get; set; } = null!;

    [StringLength(64)]
    public string Ip { get; set; } = null!;

    [Column()]
    public DateTime Date { get; set; }
}
