using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("post_shares")]
public partial class PostShare
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int PostId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual User? User { get; set; }

    public virtual Post? Post { get; set; }
}
