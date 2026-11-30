using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("reported_posts")]
public partial class ReportedPost
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int PostId { get; set; }

    public int UserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual Post? Post { get; set; }

    public virtual User? User { get; set; }
}
