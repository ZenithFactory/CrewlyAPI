using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("events")]
public partial class Event
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    [InverseProperty("Event")]
    public virtual ICollection<EventQuest> EventQuests { get; set; } = new List<EventQuest>();
}
