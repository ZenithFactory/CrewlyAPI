using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_reports")]
public partial class UserReport
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ReportedId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }

    public virtual User? ReportedUser { get; set; }
}
