using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("event_user_quests")]
[Index("EventQuestId", Name = "EVENT_USER_QUESTS_QUESTID_TO_QUESTSID")]
[Index("UserId", Name = "EVENT_USER_QUESTS_USERID_TO_USERSID")]
public partial class EventUserQuest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int EventQuestId { get; set; }

    public int Progress { get; set; }

    public bool Completed { get; set; }

    [Column()]
    public DateTime? Date { get; set; }

    [ForeignKey("EventQuestId")]
    [InverseProperty("EventUserQuests")]
    public virtual EventQuest EventQuest { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("EventUserQuests")]
    public virtual User User { get; set; } = null!;
}
