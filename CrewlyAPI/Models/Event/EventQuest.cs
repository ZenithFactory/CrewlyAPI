using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("event_quests")]
[Index("EventId", Name = "EVENT_QUESTS_EVENT_ID_TO_EVETSID")]
public partial class EventQuest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int EventId { get; set; }

    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(1024)]
    public string Description { get; set; } = null!;

    [Column("type")]
    public string Type { get; set; } = null!;

    public int GoalCount { get; set; }

    public int Reward { get; set; }

    [ForeignKey("EventId")]
    [InverseProperty("EventQuests")]
    public virtual Event Event { get; set; } = null!;

    [InverseProperty("EventQuest")]
    public virtual ICollection<EventUserQuest> EventUserQuests { get; set; } = new List<EventUserQuest>();
}
