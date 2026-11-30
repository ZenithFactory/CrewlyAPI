using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("event_points")]
public partial class EventPoint
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int EventId { get; set; }

    public int UserId { get; set; }

    public int Points { get; set; }
}
